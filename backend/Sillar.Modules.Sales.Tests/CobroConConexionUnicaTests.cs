using System.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Sillar.Core;
using Sillar.Core.Contracts;
using Sillar.Core.Data;
using Sillar.Core.Domain;
using Sillar.Core.Modularity;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Contracts;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Pedidos;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales.Tests;

[Collection("SalesDb")]
public sealed class CobroConConexionUnicaTests(SalesDbFixture fixture) : IClassFixture<SalesDbFixture>
{
    private sealed class Registro : IModuleRegistry
    {
        public bool IsActive(string code) => code is "core" or "catalog" or "crm" or "sales";
        public IReadOnlyList<ActiveModule> GetActive() => [];
    }

    private async Task EnInstalacion(Func<CoreDbContext, SalesDbContext, IModuleAuthorization, AdminUser, AdminSession, string, Task> scenario)
    {
        var ct = TestContext.Current.CancellationToken;
        await fixture.EnBasePropiaConMonedaAcreditadaAsync(async connection =>
        {
            var pool = new NpgsqlConnectionStringBuilder(connection) { MaxPoolSize = 1, Timeout = 3, ApplicationName = "pago-una-conexion" }.ConnectionString;
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [NodeIdentity.SettingKey] = "principal" }).Build();
            var services = new ServiceCollection(); services.AddLogging();
            services.AddCoreEssentials(config, pool); services.AddCoreAuthentication();
            services.AddSingleton(new DeclaredModules([new CoreModule(), new SalesModule()]));
            services.AddSingleton<IModuleRegistry>(new Registro());
            await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            await using var scope = provider.CreateAsyncScope();
            var core = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
            var actor = await core.AdminUsers.SingleAsync(ct); var now = DateTimeOffset.UtcNow;
            var session = new AdminSession { AdminUserId = actor.AdminUserId, AdminSessionId = Guid.NewGuid(),
                TokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
                CsrfTokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
                IssuedAt = now, LastSeenAt = now, ExpiresAt = now.AddHours(1) };
            core.AdminSessions.Add(session); await core.SaveChangesAsync(ct);
            scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([
                    new(ClaimTypes.NameIdentifier, actor.AdminUserId.ToString()),
                    new("sillar:admin:session_id", session.AdminSessionId.ToString())
                ], "prueba-fisica"))
            };
            var authority = scope.ServiceProvider.GetRequiredService<IModuleAuthorization>();
            await using var db = new SalesDbContext(new DbContextOptionsBuilder<SalesDbContext>().UseNpgsql(pool).Options,
                new NodeIdentity("principal"), TimeProvider.System);
            await scenario(core, db, authority, actor, session, connection);
        }, ct);
    }
    [Fact]
    public async Task Cobrar_y_cambiar_estado_releen_CORE_sin_pedir_segunda_conexion()
    {
        var ct = TestContext.Current.CancellationToken;
        await EnInstalacion(async (core, db, authority, actor, session, connection) =>
        {
            var now = DateTimeOffset.UtcNow;
            var customer = Guid.CreateVersion7();
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO crm.customers(customer_id,full_name,email,origin_node) VALUES({customer},'Cliente prueba',{$"{customer:N}@prueba.test"},'principal')", ct);
            var order = new Order { CustomerId = customer, CustomerFullName = "Cliente prueba", CustomerEmail = "cliente@prueba.test",
                OrderCode = "2026-0201", CurrencyCode = "PEN", TotalAmount = 10, Status = OrderStatus.PendingPayment, PaymentDueAt = now.AddHours(48) };
            db.Orders.Add(order); await db.SaveChangesAsync(ct);
            var service = new GestionDePedidos(db, authority, TimeProvider.System);
            Assert.True((await service.RegistrarPagoAsync(order.OrderCode, new(Guid.NewGuid(), PaymentMethod.Yape, 10, null, true), ct)).Success);
            var paid = await db.Orders.AsNoTracking().SingleAsync(ct);
            Assert.Equal(OrderStatus.Preparing, paid.Status);
            Assert.True((await service.CambiarAsync(order.OrderCode, new("ready", paid.RowVersion, null), ct)).Success);
            var payment = await db.OrderPayments.AsNoTracking().SingleAsync(ct);
            Assert.Equal(actor.FullName, payment.RegisteredBy); Assert.Equal(actor.AdminUserId, payment.RegisteredByAdminUserLocalId);
            Assert.Equal(actor.HomeNode, payment.RegisteredByAdminUserHomeNode);
            Assert.Equal(OrderStatus.ReadyForPickup, (await db.Orders.AsNoTracking().SingleAsync(ct)).Status);

            // El contexto prestado no confirma ni cierra la transacción del llamador.
            await using (var outer = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct))
            {
                var current = await db.Orders.AsNoTracking().SingleAsync(ct);
                Assert.True((await service.CambiarAsync(order.OrderCode, new("cancel", current.RowVersion, "Prueba de rollback"), ct)).Success);
                Assert.Equal(ConnectionState.Open, db.Database.GetDbConnection().State);
                Assert.Equal(OrderStatus.Cancelled, (await db.Orders.AsNoTracking().SingleAsync(ct)).Status);
                await outer.RollbackAsync(ct);
            }
            db.ChangeTracker.Clear();
            Assert.Equal(OrderStatus.ReadyForPickup, (await db.Orders.AsNoTracking().SingleAsync(ct)).Status);
            foreach (var isolation in new[] { IsolationLevel.RepeatableRead, IsolationLevel.Serializable })
            {
                await using var stale = await db.Database.BeginTransactionAsync(isolation, ct);
                var denied = await Assert.ThrowsAsync<ModuleAccessDeniedException>(() => authority.RequireInTransactionAsync("sales", "pay", stale.GetDbTransaction(), ct));
                Assert.Equal(503, denied.StatusCode);
                Assert.Equal(ConnectionState.Open, db.Database.GetDbConnection().State);
                Assert.Equal(1, await db.Database.SqlQueryRaw<int>("SELECT 1 AS \"Value\"").SingleAsync(ct));
                await stale.RollbackAsync(ct);
            }

            // La base contenedora del arnés también es propia, pero no es la instalación del escenario.
            await using var other = new NpgsqlConnection(fixture.ConnectionString);
            await other.OpenAsync(ct);
            await using var otherTransaction = await other.BeginTransactionAsync(ct);
            Assert.Equal(503, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(() =>
                authority.RequireInTransactionAsync("sales", "pay", otherTransaction, ct))).StatusCode);
            Assert.Equal(ConnectionState.Open, other.State);
            await otherTransaction.RollbackAsync(ct);
        });
    }

    [Fact]
    public async Task La_revocacion_confirmada_mientras_se_espera_el_pedido_impide_la_escritura()
    {
        var ct = TestContext.Current.CancellationToken;
        await EnInstalacion(async (core, db, authority, actor, session, connection) =>
        {
            await using var control = new CoreDbContext(CoreDataServiceExtensions.BuildOptions(
                new NpgsqlConnectionStringBuilder(connection) { Pooling = false }.ConnectionString),
                new NodeIdentity("principal"), TimeProvider.System);
            foreach (var operation in new[] { "pay", "manage" })
            foreach (var revokeSession in new[] { false, true })
            {
                var customer = Guid.CreateVersion7();
                await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO crm.customers(customer_id,full_name,email,origin_node) VALUES({customer},'Cliente prueba',{$"{customer:N}@prueba.test"},'principal')", ct);
                var order = new Order { CustomerId = customer, CustomerFullName = "Cliente prueba", CustomerEmail = "cliente@prueba.test",
                    OrderCode = $"2026-{Guid.NewGuid():N}", CurrencyCode = "PEN", TotalAmount = 10,
                    Status = OrderStatus.PendingPayment, PaymentDueAt = DateTimeOffset.UtcNow.AddHours(48) };
                db.Orders.Add(order); await db.SaveChangesAsync(ct);
                await using var block = await control.Database.BeginTransactionAsync(ct);
                await control.Database.ExecuteSqlInterpolatedAsync($"SELECT order_id FROM sales.orders WHERE order_id={order.OrderId} FOR UPDATE", ct);
                var service = new GestionDePedidos(db, authority, TimeProvider.System);
                var pending = operation == "pay"
                    ? service.RegistrarPagoAsync(order.OrderCode, new(Guid.NewGuid(), PaymentMethod.Yape, 10, null, true), ct)
                    : service.CambiarAsync(order.OrderCode, new("cancel", order.RowVersion, "Solicitud del cliente"), ct);
                try
                {
                    using var wait = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    wait.CancelAfter(TimeSpan.FromSeconds(15));
                    while (true)
                    {
                        await control.Database.ExecuteSqlRawAsync("SELECT pg_stat_clear_snapshot()", wait.Token);
                        if (await control.Database.SqlQueryRaw<bool>("""
                            SELECT EXISTS (SELECT 1 FROM pg_stat_activity
                            WHERE application_name='pago-una-conexion' AND wait_event_type='Lock') AS "Value"
                            """).SingleAsync(wait.Token)) break;
                        Assert.False(pending.IsCompleted, "La operación debe esperar el bloqueo real antes de revocar.");
                        await Task.Delay(25, wait.Token);
                    }
                    if (revokeSession)
                        await control.AdminSessions.Where(s => s.AdminSessionId == session.AdminSessionId)
                            .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow), ct);
                    else
                    {
                        control.ModuleOperationPermissions.Add(new ModuleOperationPermission { AdminUserId = actor.AdminUserId,
                            ModuleCode = "sales", OperationCode = operation, Allowed = false, UpdatedAt = DateTimeOffset.UtcNow });
                        await control.SaveChangesAsync(ct);
                    }
                    await block.CommitAsync(ct);
                    var denial = await Assert.ThrowsAsync<ModuleAccessDeniedException>(async () => await pending);
                    Assert.Equal(revokeSession ? 401 : 403, denial.StatusCode);
                    Assert.Equal(0, await db.OrderPayments.CountAsync(p => p.OrderId == order.OrderId, ct));
                    Assert.Equal(OrderStatus.PendingPayment, (await db.Orders.AsNoTracking().SingleAsync(p => p.OrderId == order.OrderId, ct)).Status);
                }
                finally
                {
                    if (block.GetDbTransaction().Connection is not null) await block.RollbackAsync(ct);
                    try { await pending; } catch { /* Se conserva la aserción original; no queda una operación viva. */ }
                    await control.ModuleOperationPermissions.Where(p => p.AdminUserId == actor.AdminUserId).ExecuteDeleteAsync(ct);
                    await control.AdminSessions.Where(s => s.AdminSessionId == session.AdminSessionId)
                        .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevokedAt, (DateTimeOffset?)null), ct);
                    control.ChangeTracker.Clear(); db.ChangeTracker.Clear();
                }
            }
        });
    }
}
