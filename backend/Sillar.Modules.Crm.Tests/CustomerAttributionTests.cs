using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Sillar.Core.Contracts;
using Sillar.Modules.Crm.Authentication;
using Sillar.Modules.Crm.Data;
using Sillar.Modules.Crm.Domain;
using Sillar.Modules.Crm.Profiles;
using Sillar.Shared.Data;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Crm.Tests;

[Collection("CrmDb")]
public sealed class CustomerAttributionTests(CrmDbFixture fixture) : IClassFixture<CrmDbFixture>
{
    private sealed class Accesor : IHttpContextAccessor { public HttpContext? HttpContext { get; set; } }
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private CrmDbContext Context(string node, string? connection = null) => new(
        new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection ?? fixture.ConnectionString,
            n => n.MigrationsHistoryTable(CrmDbContext.MigrationsHistoryTable, CrmDbContext.Schema)).Options,
        new NodeIdentity(node), TimeProvider.System);

    private async Task<(Customer Customer, CustomerAccount Account, CustomerSession Session, CurrentCustomer Current)> Seed()
    {
        await fixture.CleanAllTablesAsync();
        await using var origin = Context("origen-de-la-ficha");
        var customer = new Customer { FullName = "Nombre al actuar", Email = "atribucion@ejemplo.pe", IsActive = true };
        origin.Customers.Add(customer);
        await origin.SaveChangesAsync(Ct);
        await using var accountNode = Context("nodo-de-la-cuenta");
        var account = new CustomerAccount { CustomerId = customer.CustomerId, PasswordHash = Guid.NewGuid().ToString("N"),
            HomeNode = "no-obedecer-entrada", EmailVerifiedAt = DateTimeOffset.UtcNow };
        accountNode.CustomerAccounts.Add(account);
        // Cubre expresamente el overload síncrono booleano.
        accountNode.SaveChanges(true);
        var now = DateTimeOffset.UtcNow;
        var session = new CustomerSession { CustomerAccountId = account.CustomerAccountId,
            TokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
            CsrfTokenHash = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)),
            IssuedAt = now, LastSeenAt = now, ExpiresAt = now.AddHours(2) };
        accountNode.CustomerSessions.Add(session);
        await accountNode.SaveChangesAsync(Ct);
        var current = new CurrentCustomer(new Accesor { HttpContext = new DefaultHttpContext {
            User = new ClaimsPrincipal(new ClaimsIdentity([
                new Claim(CustomerSessionClaims.CustomerId, customer.CustomerId.ToString()),
                new Claim(CustomerSessionClaims.AccountId, account.CustomerAccountId.ToString()),
                new Claim(CustomerSessionClaims.SessionId, session.CustomerSessionId.ToString()),
                new Claim(CustomerSessionClaims.EmailVerified, "false")], "prueba")) } });
        return (customer, account, session, current);
    }

    [Fact]
    public async Task Fotografia_usa_la_cuenta_persistida_y_la_sesion_actual_no_el_origen_de_la_ficha()
    {
        var seed = await Seed();
        await using var db = Context("otro-nodo-de-lectura");
        var reader = new CustomerAttributionReader(db, seed.Current, new("otro-nodo-de-lectura"), TimeProvider.System);
        var snapshot = await reader.ReadAsync(Ct);
        Assert.NotNull(snapshot);
        Assert.Equal("nodo-de-la-cuenta", snapshot.HomeNode);
        Assert.Equal(seed.Account.CustomerAccountId, snapshot.AccountLocalId);
        Assert.Equal("origen-de-la-ficha", seed.Customer.OriginNode);
        Assert.True(snapshot.EmailVerified); // La marca vieja de la petición dice false.
        await db.Customers.Where(x => x.CustomerId == seed.Customer.CustomerId)
            .ExecuteUpdateAsync(x => x.SetProperty(c => c.FullName, "Nombre posterior"), Ct);
        Assert.Equal("Nombre al actuar", snapshot.DisplayName);
        Assert.Equal("Nombre posterior", (await reader.ReadAsync(Ct))!.DisplayName);
        await db.CustomerSessions.Where(x => x.CustomerSessionId == seed.Session.CustomerSessionId)
            .ExecuteUpdateAsync(x => x.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow), Ct);
        Assert.Null(await reader.ReadAsync(Ct));
    }

    [Theory]
    [InlineData("UPDATE crm.customer_accounts SET home_node = 'reescrito'")]
    [InlineData("UPDATE crm.customer_accounts SET home_node = ''")]
    public async Task SQL_no_reescribe_el_nodo_de_la_cuenta(string sql)
    {
        await Seed();
        await using var db = fixture.CreateContext();
        var ex = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql, Ct));
        Assert.Equal("23514", ex.SqlState);
        Assert.Equal("nodo-de-la-cuenta", await db.CustomerAccounts.Select(x => x.HomeNode).SingleAsync(Ct));
    }

    [Fact]
    public async Task Una_conexion_relee_revocaciones_y_no_cierra_ni_confirma_la_transaccion_ajena()
    {
        var seed = await Seed();
        var builder = new NpgsqlConnectionStringBuilder(fixture.ConnectionString) { MaxPoolSize = 1, Timeout = 3 };
        await using var db = Context("lector", builder.ConnectionString);
        var reader = new CustomerAttributionReader(db, seed.Current, new("lector"), TimeProvider.System);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, Ct);
        Assert.NotNull(await reader.ReadInTransactionAsync(tx.GetDbTransaction(), Ct));
        await using (var control = Context("control"))
            await control.CustomerSessions.Where(x => x.CustomerSessionId == seed.Session.CustomerSessionId)
                .ExecuteUpdateAsync(x => x.SetProperty(s => s.RevokedAt, DateTimeOffset.UtcNow), Ct);
        Assert.Null(await reader.ReadInTransactionAsync(tx.GetDbTransaction(), Ct));
        Assert.Equal(ConnectionState.Open, db.Database.GetDbConnection().State);
        await tx.RollbackAsync(Ct);
    }

    [Theory]
    [InlineData(IsolationLevel.RepeatableRead)]
    [InlineData(IsolationLevel.Serializable)]
    public async Task Rechaza_instantaneas_que_pueden_ocultar_una_revocacion(IsolationLevel isolation)
    {
        var seed = await Seed();
        await using var db = fixture.CreateContext();
        var reader = new CustomerAttributionReader(db, seed.Current, new("lector"), TimeProvider.System);
        await using var tx = await db.Database.BeginTransactionAsync(isolation, Ct);
        Assert.Equal(503, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(
            () => reader.ReadInTransactionAsync(tx.GetDbTransaction(), Ct))).StatusCode);
        Assert.Equal(ConnectionState.Open, db.Database.GetDbConnection().State);
        await tx.RollbackAsync(Ct);
    }

    [Fact]
    public async Task Migrar_cuentas_anteriores_exige_nodo_explicito_y_preserva_las_fechas()
    {
        await fixture.CleanAllTablesAsync();
        await using var db = fixture.CreateContext();
        var previous = "20260922115958_CrmCustomersEmailTrimAuthority";
        var id = Guid.CreateVersion7();
        try
        {
            await db.GetService<IMigrator>().MigrateAsync(previous, Ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO crm.customers(customer_id,full_name,email,is_active,origin_node)
                  VALUES ({id},'Cuenta anterior','anterior@ejemplo.pe',true,'origen-ajeno');
                INSERT INTO crm.customer_accounts(customer_id,password_hash,created_at,updated_at)
                  VALUES ({id},'hash-anterior','2026-01-02T00:00:00Z','2026-01-03T00:00:00Z');
                """, Ct);
            var noNode = new NpgsqlConnectionStringBuilder(fixture.ConnectionString) { Options = null };
            await using (var missing = Context("no-se-usa", noNode.ConnectionString))
            {
                var ex = await Assert.ThrowsAsync<PostgresException>(() => missing.Database.MigrateAsync(Ct));
                Assert.Equal("22023", ex.SqlState);
            }
            Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT count(*)::int AS \"Value\" FROM information_schema.columns WHERE table_schema='crm' AND table_name='customer_accounts' AND column_name='home_node'").SingleAsync(Ct));
            var configured = NodoConfiguradoParaMigrar.ConNodo(noNode.ConnectionString, "cuenta anterior 2");
            await using (var withNode = Context("no-se-usa", configured)) await withNode.Database.MigrateAsync(Ct);
            var account = await db.CustomerAccounts.SingleAsync(Ct);
            Assert.Equal("cuenta anterior 2", account.HomeNode);
            Assert.Equal(DateTimeOffset.Parse("2026-01-02T00:00:00Z"), account.CreatedAt);
            Assert.Equal(DateTimeOffset.Parse("2026-01-03T00:00:00Z"), account.UpdatedAt);
            var refusal = await Assert.ThrowsAsync<InvalidOperationException>(() => db.GetService<IMigrator>().MigrateAsync(previous, Ct));
            Assert.Equal("55000", Assert.IsType<PostgresException>(refusal.GetBaseException()).SqlState);
        }
        finally
        {
            await fixture.CleanAllTablesAsync();
            await db.Database.MigrateAsync(Ct);
        }
    }
}
