using Microsoft.EntityFrameworkCore.Storage;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Sillar.Core.Contracts;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Sales.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;
using Sillar.Modules.Sales.Pedidos;

namespace Sillar.Modules.Sales.Tests;

[Collection("SalesDb")]
public sealed class AvisosDePagoPersistenciaTests(SalesDbFixture fixture) : IClassFixture<SalesDbFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 18, 0, 0, TimeSpan.Zero);
    private sealed class Reloj : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Identidad(Guid owner) : ICurrentCustomerAttribution
    {
        public CustomerAttribution? Person { get; set; } = new(owner, 31, "Clienta congelada", "nodo-de-cuenta", true);
        public int Calls { get; private set; }
        public int? RevokeAt { get; init; }
        public Task<CustomerAttribution?> ReadAsync(CancellationToken ct)
            => Task.FromResult(++Calls == RevokeAt ? null : Person);
        public Task<CustomerAttribution?> ReadInTransactionAsync(DbTransaction tx, CancellationToken ct)
        { Assert.NotNull(tx.Connection); return ReadAsync(ct); }
    }
    private sealed class Personal : IModuleAuthorization
    {
        public Task<AuthorizedAdmin> RequireAsync(string m, string o, CancellationToken ct)
            => Task.FromResult(new AuthorizedAdmin(7, "Personal", "principal", "personal@ejemplo.pe", AdminRole.Admin));
    }
    private static async Task<Order> Crear(SalesDbContext db, string status = OrderStatus.PendingPayment, bool late = false)
    {
        var id = Guid.CreateVersion7();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO crm.customers(customer_id,full_name,email,origin_node) VALUES({id},'Clienta',{$"{id:N}@prueba.pe"},'origen-ficha')", Ct);
        var order = new Order { OrderCode = $"2026-{Guid.CreateVersion7():N}", CustomerId = id,
            CustomerFullName = "Nombre al comprar", CustomerEmail = $"{id:N}@prueba.pe", TotalAmount = 10, CurrencyCode = "PEN",
            Status = status, PaymentDueAt = late ? Now.AddHours(-1) : Now.AddHours(48) };
        db.Orders.Add(order); await db.SaveChangesAsync(Ct); return order;
    }
    private static AvisosDePago Service(SalesDbContext db, Identidad person) => new(db, person, new Reloj());
    private static InformarPago Input() => new(Guid.NewGuid(), "  operacion-del-cliente  ");

    [Theory]
    [InlineData(OrderStatus.PendingPayment, false, OrderStatus.PaymentToVerify, 1)]
    [InlineData(OrderStatus.PendingPayment, true, OrderStatus.Expired, 1)]
    [InlineData(OrderStatus.Expired, true, OrderStatus.Expired, 0)]
    [InlineData(OrderStatus.PaymentToVerify, true, OrderStatus.PaymentToVerify, 0)]
    public async Task Avisar_conserva_autoria_sin_cobrar_y_no_rescata_un_vencido(string status, bool late, string expected, int changes)
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db, status, late); var identity = new Identidad(order.CustomerId);
        Assert.True((await Service(db, identity).InformarAsync(order.OrderCode, Input(), Ct)).Success);
        var notice = await db.OrderPaymentNotices.AsNoTracking().SingleAsync(x => x.OrderId == order.OrderId, Ct);
        Assert.Equal("Clienta congelada", notice.ReportedByName);
        Assert.Equal(31, notice.ReportedByCustomerAccountLocalId); Assert.Equal("nodo-de-cuenta", notice.ReportedByCustomerAccountHomeNode);
        Assert.Equal("principal", notice.OriginNode); Assert.Equal("operacion-del-cliente", notice.Reference); Assert.Equal(late, notice.WasLate);
        Assert.Equal(expected, order.Status); Assert.Equal(2, identity.Calls);
        Assert.False(await db.OrderPayments.AnyAsync(x => x.OrderId == order.OrderId, Ct));
        var history = await db.OrderStatusChanges.Where(x => x.OrderId == order.OrderId).ToListAsync(Ct);
        Assert.Equal(changes, history.Count);
        foreach (var change in history) { Assert.Null(change.Atribucion()); Assert.Equal(notice.OrderPaymentNoticeId, change.PaymentNoticeId); }
        identity.Person = identity.Person! with { DisplayName = "Nombre posterior" };
        Assert.Equal("Clienta congelada", (await AvisosDePago.LeerAsync(db, order.OrderId, Ct)).Single().ReportedBy);
        Assert.True((await new GestionDePedidos(db, new Personal(), new Reloj()).ObtenerAsync(order.OrderCode, Ct))!.Order.NeedsAttention);
    }

    [Fact]
    public async Task Reintento_conserva_un_aviso_incluso_despues_de_atender_y_rechaza_otro_contenido()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db); var input = Input(); var service = Service(db, new(order.CustomerId));
        Assert.True((await service.InformarAsync(order.OrderCode, input, Ct)).Success);
        order.Status = OrderStatus.Preparing; await db.SaveChangesAsync(Ct);
        Assert.True((await service.InformarAsync(order.OrderCode, input, Ct)).Replayed);
        Assert.Equal(409, (await service.InformarAsync(order.OrderCode, input with { Reference = "otro" }, Ct)).StatusCode);
        Assert.Equal(1, await db.OrderPaymentNotices.CountAsync(x => x.OrderId == order.OrderId, Ct));
        Assert.Equal(1, await db.OrderStatusChanges.CountAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Theory]
    [InlineData(OrderStatus.Preparing)]
    [InlineData(OrderStatus.ReadyForPickup)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    public async Task Pedido_atendido_o_cerrado_no_recibe_avisos_nuevos(string status)
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db, status);
        Assert.Equal(409, (await Service(db, new(order.CustomerId)).InformarAsync(order.OrderCode, Input(), Ct)).StatusCode);
        Assert.False(await db.OrderPaymentNotices.AnyAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Fact]
    public async Task La_operacion_exige_propietario_sesion_y_correo_verificado()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db); var identity = new Identidad(Guid.NewGuid()); var service = Service(db, identity);
        var missing = await service.InformarAsync("inexistente", Input(), Ct);
        Assert.Equal(missing, await service.InformarAsync(order.OrderCode, Input(), Ct)); Assert.Equal(404, missing.StatusCode);
        identity.Person = null;
        Assert.Equal(401, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(() => service.InformarAsync(order.OrderCode, Input(), Ct))).StatusCode);
        identity.Person = new(order.CustomerId, 31, "Nombre", "principal", false);
        Assert.Equal(403, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(() => service.InformarAsync(order.OrderCode, Input(), Ct))).StatusCode);
        Assert.False(await db.OrderPaymentNotices.AnyAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Fact]
    public async Task La_relectura_tras_el_bloqueo_rechaza_una_identidad_revocada()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db); var identity = new Identidad(order.CustomerId) { RevokeAt = 2 };
        Assert.Equal(401, (await Assert.ThrowsAsync<ModuleAccessDeniedException>(() => Service(db, identity).InformarAsync(order.OrderCode, Input(), Ct))).StatusCode);
        Assert.False(await db.OrderPaymentNotices.AnyAsync(x => x.OrderId == order.OrderId, Ct));
        Assert.Equal(OrderStatus.PendingPayment, order.Status);
    }

    [Fact]
    public async Task Limita_los_avisos_nuevos_sin_impedir_repetir_un_intento_conocido()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db); var service = Service(db, new(order.CustomerId)); var first = Input();
        Assert.True((await service.InformarAsync(order.OrderCode, first, Ct)).Success);
        for (var i = 1; i < 20; i++) Assert.True((await service.InformarAsync(order.OrderCode, Input(), Ct)).Success);
        Assert.Equal(409, (await service.InformarAsync(order.OrderCode, Input(), Ct)).StatusCode);
        Assert.True((await service.InformarAsync(order.OrderCode, first, Ct)).Replayed);
        Assert.Equal(20, await db.OrderPaymentNotices.CountAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Theory]
    [InlineData("UPDATE sales.order_payment_notices SET reported_by_name='Reescrito' WHERE order_id={0}")]
    [InlineData("DELETE FROM sales.order_payment_notices WHERE order_id={0}")]
    [InlineData("UPDATE sales.order_status_changes SET payment_notice_id=NULL WHERE order_id={0}")]
    [InlineData("DELETE FROM sales.order_status_changes WHERE order_id={0}")]
    public async Task SQL_conserva_aviso_y_vinculo_del_historial(string sql)
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db);
        Assert.True((await Service(db, new(order.CustomerId)).InformarAsync(order.OrderCode, Input(), Ct)).Success);
        await tx.CreateSavepointAsync("negativa", Ct);
        var ex = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql, [order.OrderId], Ct));
        Assert.Equal("23514", ex.SqlState); await tx.RollbackToSavepointAsync("negativa", Ct);
        Assert.Equal(1, await db.OrderPaymentNotices.CountAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Fact]
    public async Task Un_fallo_al_asentar_historia_no_deja_aviso_ni_cambio_de_estado()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE FUNCTION pg_temp.rechazar_historia_aviso() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN RAISE EXCEPTION 'Fallo provocado de historial' USING ERRCODE='23514'; END $$;
            CREATE TRIGGER prueba_rechazo_aviso BEFORE INSERT ON sales.order_status_changes
              FOR EACH ROW EXECUTE FUNCTION pg_temp.rechazar_historia_aviso();
            """, Ct);
        await Assert.ThrowsAsync<DbUpdateException>(() => Service(db, new(order.CustomerId)).InformarAsync(order.OrderCode, Input(), Ct));
        Assert.Equal(OrderStatus.PendingPayment, (await db.Orders.AsNoTracking().SingleAsync(x => x.OrderId == order.OrderId, Ct)).Status);
        Assert.False(await db.OrderPaymentNotices.AnyAsync(x => x.OrderId == order.OrderId, Ct));
    }

    [Fact]
    public async Task Revertir_migracion_con_avisos_se_niega_sin_perder_evidencia()
    {
        await using var db = fixture.NuevoContexto(new Reloj()); await using var tx = await db.Database.BeginTransactionAsync(Ct);
        var order = await Crear(db);
        Assert.True((await Service(db, new(order.CustomerId)).InformarAsync(order.OrderCode, Input(), Ct)).Success);
        var script = db.GetService<IMigrator>().GenerateScript("20261129195655_AvisosDePagoDelCliente", "20261128223201_ConfiguracionDeCompraYSerieAnual", MigrationsSqlGenerationOptions.NoTransactions);
        await tx.CreateSavepointAsync("antes_de_revertir", Ct);
        await using var cmd = db.Database.GetDbConnection().CreateCommand();
        cmd.Transaction = tx.GetDbTransaction(); cmd.CommandText = script;
        var ex = await Assert.ThrowsAsync<PostgresException>(() => cmd.ExecuteNonQueryAsync(Ct)); Assert.Equal("55000", ex.SqlState);
        await tx.RollbackToSavepointAsync("antes_de_revertir", Ct);
        Assert.Equal(1, await db.OrderPaymentNotices.CountAsync(x => x.OrderId == order.OrderId, Ct));
    }
}
