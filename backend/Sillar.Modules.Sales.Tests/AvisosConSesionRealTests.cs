using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Sillar.Core.Contracts;
using Sillar.Modules.Crm;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Crm.Data;
using Sillar.Modules.Crm.Domain;
using Sillar.Modules.Sales.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;
using Sillar.Modules.Sales.Pedidos;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales.Tests;

[Collection("SalesDb")]
public sealed class AvisosConSesionRealTests(SalesDbFixture fixture) : IClassFixture<SalesDbFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private static SalesDbContext Sales(string connection) => new(
        new DbContextOptionsBuilder<SalesDbContext>().UseNpgsql(connection).Options, new("principal"), TimeProvider.System);

    private async Task EnInstalacion(Func<IServiceProvider, string, Order, CustomerSession, Task> scenario)
    {
        await fixture.EnBasePropiaConMonedaAcreditadaAsync(async connection =>
        {
            var pool = new NpgsqlConnectionStringBuilder(connection) { MaxPoolSize = 1, Timeout = 3, ApplicationName = "aviso-una-conexion" }.ConnectionString;
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> {
                ["ConnectionStrings:Default"] = pool, [NodeIdentity.SettingKey] = "nodo-de-cuenta" }).Build();
            var services = new ServiceCollection(); services.AddLogging(); services.AddHttpContextAccessor();
            services.AddSingleton(TimeProvider.System); new CrmModule().RegisterServices(services, config);
            await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            await using var scope = provider.CreateAsyncScope();
            var crm = scope.ServiceProvider.GetRequiredService<CrmDbContext>();
            var customer = new Customer { FullName = "Nombre actual", Email = "sesion-real@prueba.test", IsActive = true };
            crm.Customers.Add(customer); await crm.SaveChangesAsync(Ct);
            var account = new CustomerAccount { CustomerId = customer.CustomerId,
                PasswordHash = Guid.NewGuid().ToString("N"), EmailVerifiedAt = DateTimeOffset.UtcNow };
            crm.CustomerAccounts.Add(account); await crm.SaveChangesAsync(Ct);
            var now = DateTimeOffset.UtcNow;
            var session = new CustomerSession { CustomerAccountId = account.CustomerAccountId,
                TokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
                CsrfTokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
                IssuedAt = now, LastSeenAt = now, ExpiresAt = now.AddHours(1) };
            crm.CustomerSessions.Add(session); await crm.SaveChangesAsync(Ct);
            scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext = new DefaultHttpContext {
                User = new ClaimsPrincipal(new ClaimsIdentity([
                    new("sillar:customer:customer_id", customer.CustomerId.ToString()),
                    new("sillar:customer:account_id", account.CustomerAccountId.ToString()),
                    new("sillar:customer:session_id", session.CustomerSessionId.ToString())], "prueba-fisica")) };
            await using var db = Sales(pool);
            var order = new Order { CustomerId = customer.CustomerId, CustomerFullName = "Nombre al comprar",
                CustomerEmail = customer.Email, OrderCode = "2026-0301", CurrencyCode = "PEN", TotalAmount = 10,
                Status = OrderStatus.PendingPayment, PaymentDueAt = now.AddHours(48) };
            db.Orders.Add(order); await db.SaveChangesAsync(Ct);
            await scenario(provider, pool, order, session);
        }, Ct);
    }

    [Fact]
    public async Task Dos_intentos_simultaneos_con_una_conexion_producen_un_aviso_y_respetan_rollback_ajeno()
    {
        await EnInstalacion(async (provider, pool, order, session) =>
        {
            var input = new InformarPago(Guid.NewGuid(), "unica");
            async Task<ResultadoDeAviso> Send()
            {
                await using var scope = provider.CreateAsyncScope(); await using var db = Sales(pool);
                return await new AvisosDePago(db, scope.ServiceProvider.GetRequiredService<ICurrentCustomerAttribution>(), TimeProvider.System)
                    .InformarAsync(order.OrderCode, input, Ct);
            }
            var results = await Task.WhenAll(Send(), Send());
            Assert.All(results, result => Assert.True(result.Success)); Assert.Single(results, x => x.Replayed);
            await using var scope = provider.CreateAsyncScope(); await using var data = Sales(pool);
            var saved = await data.OrderPaymentNotices.AsNoTracking().SingleAsync(Ct);
            Assert.Equal("Nombre actual", saved.ReportedByName); Assert.Equal("nodo-de-cuenta", saved.ReportedByCustomerAccountHomeNode);
            Assert.Equal("principal", saved.OriginNode); Assert.False(await data.OrderPayments.AnyAsync(Ct));
            await using (var outer = await data.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, Ct))
            {
                var service = new AvisosDePago(data, scope.ServiceProvider.GetRequiredService<ICurrentCustomerAttribution>(), TimeProvider.System);
                Assert.True((await service.InformarAsync(order.OrderCode, new(Guid.NewGuid(), "se deshace"), Ct)).Success);
                Assert.Equal(2, await data.OrderPaymentNotices.CountAsync(Ct));
                Assert.Equal(ConnectionState.Open, data.Database.GetDbConnection().State);
                await outer.RollbackAsync(Ct);
            }
            Assert.Equal(1, await data.OrderPaymentNotices.CountAsync(Ct));
            // La base contenedora del arnés también es propia, pero no pertenece a esta instalación.
            await using var other = new NpgsqlConnection(fixture.ConnectionString);
            await other.OpenAsync(Ct); await using var otherTx = await other.BeginTransactionAsync(Ct);
            var identity = scope.ServiceProvider.GetRequiredService<ICurrentCustomerAttribution>();
            Assert.Equal(503, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(
                () => identity.ReadInTransactionAsync(otherTx, Ct))).StatusCode);
            Assert.Equal(ConnectionState.Open, other.State); await otherTx.RollbackAsync(Ct);
        });
    }

    [Fact]
    public async Task Revocar_la_sesion_durante_la_espera_del_pedido_impide_el_aviso()
    {
        await EnInstalacion(async (provider, pool, order, session) =>
        {
            await using var scope = provider.CreateAsyncScope(); await using var db = Sales(pool);
            await using var control = Sales(new NpgsqlConnectionStringBuilder(pool) { Pooling = false }.ConnectionString);
            await using var block = await control.Database.BeginTransactionAsync(Ct);
            await control.Database.ExecuteSqlInterpolatedAsync($"SELECT order_id FROM sales.orders WHERE order_id={order.OrderId} FOR UPDATE", Ct);
            var service = new AvisosDePago(db, scope.ServiceProvider.GetRequiredService<ICurrentCustomerAttribution>(), TimeProvider.System);
            var pending = service.InformarAsync(order.OrderCode, new(Guid.NewGuid(), "en espera"), Ct);
            try
            {
                using var wait = CancellationTokenSource.CreateLinkedTokenSource(Ct); wait.CancelAfter(TimeSpan.FromSeconds(15));
                while (true)
                {
                    await control.Database.ExecuteSqlRawAsync("SELECT pg_stat_clear_snapshot()", wait.Token);
                    if (await control.Database.SqlQueryRaw<bool>("""
                        SELECT EXISTS(SELECT 1 FROM pg_stat_activity WHERE application_name='aviso-una-conexion'
                        AND wait_event_type='Lock') AS "Value"
                        """).SingleAsync(wait.Token)) break;
                    Assert.False(pending.IsCompleted, "El aviso debe estar esperando el bloqueo real.");
                    await Task.Delay(25, wait.Token);
                }
                await control.Database.ExecuteSqlInterpolatedAsync($"UPDATE crm.customer_sessions SET revoked_at=now() WHERE customer_session_id={session.CustomerSessionId}", Ct);
                await block.CommitAsync(Ct);
                Assert.Equal(401, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(async () => await pending)).StatusCode);
                Assert.False(await db.OrderPaymentNotices.AnyAsync(Ct));
                Assert.Equal(OrderStatus.PendingPayment, (await db.Orders.AsNoTracking().SingleAsync(Ct)).Status);
            }
            finally
            {
                if (block.GetDbTransaction().Connection is not null) await block.RollbackAsync(Ct);
                try { await pending; } catch { /* No queda ninguna operación viva al retirar la base propia. */ }
            }
        });
    }
}
