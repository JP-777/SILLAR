using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Sillar.Core.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Migrations;
using Sillar.Modules.Sales.Pedidos;

namespace Sillar.Modules.Sales.Tests;

[Collection("SalesDb")]
public sealed class ConfiguracionDeCompraPersistenciaTests(SalesDbFixture fixture) : IClassFixture<SalesDbFixture>
{
    private sealed class Authority : IModuleAuthorization
    {
        public bool Denied { get; set; }
        public string Name { get; set; } = "Persona congelada";
        public Task<AuthorizedAdmin> RequireAsync(string module, string operation, CancellationToken ct)
        {
            Assert.Equal("sales", module); Assert.Equal("configure", operation);
            if (Denied) throw new ModuleAccessDeniedException(403, "Permiso retirado.");
            return Task.FromResult(new AuthorizedAdmin(15, Name, "nodo-cuenta", "persona@prueba.test", AdminRole.Admin));
        }
    }
    private static ConfiguracionDeCompra Service(SalesDbContext db, Authority? authority = null) => new(db, authority ?? new(), TimeProvider.System);

    [Fact]
    public async Task Instalacion_parte_de_48_horas_y_no_inventa_celular_ni_titular()
    {
        await using var db = fixture.NuevoContexto(); var ct = TestContext.Current.CancellationToken;
        var result = await Service(db).PublicaAsync(ct);
        Assert.Equal(48, result.PaymentDueHours); Assert.Null(result.YapePhone); Assert.Null(result.YapeHolder); Assert.Null(result.PaymentInstructions);
    }

    [Fact]
    public async Task Edicion_guarda_evidencia_y_autoria_congelada_en_la_misma_base()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var authority = new Authority(); var service = Service(db, authority);
        var initial = await service.ConsultarAsync(ct);
        var input = initial with { PaymentDueHours = 24, YapePhone = " 987654321 ", YapeHolder = " Tienda de prueba ", PaymentInstructions = " Texto de prueba " };
        Assert.True((await service.GuardarAsync(input, ct)).Success);
        authority.Name = "Persona renombrada";
        var current = await service.PublicaAsync(ct); Assert.Equal(24, current.PaymentDueHours);
        Assert.Equal("987654321", current.YapePhone); Assert.Equal("Tienda de prueba", current.YapeHolder);
        var change = Assert.Single(await service.HistorialAsync(ct));
        Assert.Equal("Persona congelada", change.ActorName); Assert.Equal(15, change.ActorLocalId); Assert.Equal("nodo-cuenta", change.ActorHomeNode);
        Assert.Equal(current.PaymentDueHours, change.PaymentDueHours); Assert.Equal(current.PaymentInstructions, change.PaymentInstructions);
        Assert.NotEqual(initial.Version, change.Version);
        Assert.False((await service.GuardarAsync(input, ct)).Success);
        Assert.Single(await service.HistorialAsync(ct));
    }

    [Theory]
    [InlineData(0, null, null)] [InlineData(721, null, null)]
    [InlineData(48, "987654321", null)] [InlineData(48, null, "Titular")]
    [InlineData(48, "887654321", "Titular")] [InlineData(48, "98765abcd", "Titular")]
    public async Task Valores_invalidos_no_modifican_configuracion_ni_escriben_historial(int hours, string? phone, string? holder)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var service = Service(db); var initial = await service.ConsultarAsync(ct);
        Assert.False((await service.GuardarAsync(initial with { PaymentDueHours = hours, YapePhone = phone, YapeHolder = holder }, ct)).Success);
        Assert.Equal(initial, await service.ConsultarAsync(ct)); Assert.Empty(await service.HistorialAsync(ct));
    }

    [Theory]
    [InlineData("leer")] [InlineData("guardar")] [InlineData("historial")]
    public async Task Guarda_en_la_operacion_rechaza_permiso_sin_depender_de_endpoint(string operation)
    {
        var ct = TestContext.Current.CancellationToken; await using var db = fixture.NuevoContexto();
        var service = Service(db, new Authority { Denied = true });
        await Assert.ThrowsAsync<ModuleAccessDeniedException>(async () =>
        {
            if (operation == "leer") await service.ConsultarAsync(ct);
            else if (operation == "historial") await service.HistorialAsync(ct);
            else await service.GuardarAsync(new(Guid.NewGuid(), 48, null, null, null), ct);
        });
    }

    [Fact]
    public async Task Fallo_de_evidencia_no_confirma_la_configuracion_sola()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var service = Service(db, new Authority { Name = new string('a', 301) });
        var initial = await service.ConsultarAsync(ct);
        await Assert.ThrowsAsync<DbUpdateException>(() => service.GuardarAsync(initial with { PaymentDueHours = 10 }, ct));
        Assert.Equal(initial, await service.ConsultarAsync(ct)); Assert.Empty(await service.HistorialAsync(ct));
    }

    [Theory]
    [InlineData("UPDATE sales.checkout_settings_changes SET actor_name = 'Reescrito'")]
    [InlineData("DELETE FROM sales.checkout_settings_changes")]
    public async Task SQL_no_reescribe_ni_borra_el_hecho(string sql)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var service = Service(db); var initial = await service.ConsultarAsync(ct);
        Assert.True((await service.GuardarAsync(initial with { PaymentDueHours = 12 }, ct)).Success);
        var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql, ct));
        Assert.Equal("23514", error.SqlState);
    }

    [Fact]
    public async Task Down_rechaza_perder_la_configuracion_editada()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var service = Service(db); var initial = await service.ConsultarAsync(ct);
        Assert.True((await service.GuardarAsync(initial with { PaymentDueHours = 12 }, ct)).Success);
        var guard = new ConfiguracionDeCompraYSerieAnual().DownOperations.OfType<SqlOperation>().First().Sql;
        await Assert.ThrowsAsync<PostgresException>(() => ExecuteLiteral(db, guard, ct));
    }

    [Fact]
    public async Task Serie_migrada_conserva_maximo_historico_y_rollback_devuelve_el_numero()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(); await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("INSERT INTO sales.order_series(node_code,year,last_number) VALUES ('nodo-antiguo',2030,100),('otro-nodo',2030,49)", ct);
        var customer = Guid.CreateVersion7();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO crm.customers(customer_id,full_name,email,origin_node) VALUES({customer},'Cliente prueba',{$"{customer:N}@prueba.test"},'principal')", ct);
        db.Orders.Add(new() { CustomerId = customer, CustomerFullName = "Cliente prueba", CustomerEmail = "cliente@prueba.test", OrderCode = "P-2030-0147", Status = "pending_payment", TotalAmount = 1, CurrencyCode = "PEN", PaymentDueAt = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync(ct);
        var migration = new ConfiguracionDeCompraYSerieAnual().UpOperations.OfType<SqlOperation>().Last().Sql;
        await ExecuteLiteral(db, migration, ct);
        await ExecuteLiteral(db, migration, ct); // repetir no reinicia ni suma
        var clock = new Dobles.RelojFijo(new(2030, 7, 1, 12, 0, 0, TimeSpan.Zero));
        await tx.CreateSavepointAsync("antes_numero", ct);
        Assert.Equal("2030-0148", await new OrderCodeAllocator(db, clock).SiguienteAsync(ct));
        await tx.RollbackToSavepointAsync("antes_numero", ct);
        Assert.Equal("2030-0148", await new OrderCodeAllocator(db, clock).SiguienteAsync(ct));
        Assert.Equal(2, await db.OrderSeries.CountAsync(x => x.NodeCode != OrderCodeAllocator.Scope, ct));
        Assert.Equal("P-2030-0147", (await db.Orders.SingleAsync(ct)).OrderCode);
    }
    private static async Task ExecuteLiteral(SalesDbContext db, string sql, CancellationToken ct)
    {
        // SQL de migración ya escrito: las llaves de regex no son parámetros de formato de EF.
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.Transaction = db.Database.CurrentTransaction!.GetDbTransaction();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(ct);
    }

}
