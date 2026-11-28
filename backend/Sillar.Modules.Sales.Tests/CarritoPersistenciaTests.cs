using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Core;
using Sillar.Core.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Sillar.Modules.Catalog.Contracts;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;
using Sillar.Modules.Sales.Pedidos;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales.Tests;

[Collection("SalesDb")]
public sealed class CarritoPersistenciaTests(SalesDbFixture fixture) : IClassFixture<SalesDbFixture>
{
    private static readonly TimeProvider Clock = new Dobles.RelojFijo(new(2026, 11, 28, 12, 0, 0, TimeSpan.Zero));
    private sealed record Cliente(Guid? CustomerId) : ICurrentCustomer
    {
        public string? Email => null;
        public bool EmailVerified => true;
    }
    private sealed class Publicados : IPublicSaleItems
    {
        public PublicSaleItem? Item { get; set; }
        public Task<PublicSaleItem?> ResolveAsync(string slug, string? variant, CancellationToken ct)
            => Task.FromResult(Item?.ProductSlug == slug && Item.Item.VariantValue == variant ? Item : null);
        public Task<PublicSaleItem?> ReadAsync(Guid id, CancellationToken ct)
            => Task.FromResult(Item?.Item.ItemId == id ? Item : null);
    }
    private sealed record Datos(Guid Owner, Guid Item, Publicados Public, Dobles.CatalogoDice Catalog);
    private static async Task<Datos> Seed(SalesDbContext db, CancellationToken ct)
    {
        var owner = Guid.CreateVersion7(); var product = Guid.CreateVersion7(); var item = Guid.CreateVersion7();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO crm.customers (customer_id,full_name,email,origin_node) VALUES ({owner},'Cliente de carrito',{$"{owner:N}@carrito.test"},'principal')", ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO catalog.products (id,name,slug,origin_node) VALUES ({product},'Cuaderno de prueba',{$"producto-{product:N}"},'principal')", ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO catalog.product_items (id,product_id,origin_node) VALUES ({item},{product},'principal')", ct);
        var catalog = new Dobles.CatalogoDice().Con(item, true, 4m);
        var snap = (await catalog.ObtenerItemAsync(item, ct))!;
        return new(owner, item, new() { Item = new("cuaderno", snap) }, catalog);
    }
    private static CreadorDePedidos Creator(SalesDbContext db, Datos data, IAutoridadDeMoneda? currency = null)
        => new(db, new(new Dobles.M04Dice(Dobles.Cliente(data.Owner))), data.Catalog,
            new(db, new NodeIdentity("principal"), Clock), new Dobles.AjustesDice(), currency ?? new Dobles.MonedaDice("PEN"), Clock,
            NullLogger<CreadorDePedidos>.Instance);
    private static CarritoDeCliente Cart(SalesDbContext db, Datos data, Guid? owner = null)
        => new(db, new Cliente(owner ?? data.Owner), data.Public, new Dobles.MonedaDice("PEN"), Creator(db, data));
    private static readonly SeleccionDeCarrito Selection = new("cuaderno", "Verde", 2);

    [Fact]
    public async Task Seleccion_persistente_es_idempotente_y_total_se_relee_sin_guardar_precio()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data);
        Assert.True((await cart.ElegirAsync(Selection, ct)).Success);
        var first = await cart.LeerAsync(ct); Assert.Equal(8m, first.TotalAmount); Assert.Equal("PEN", first.CurrencyCode);
        Assert.True((await cart.ElegirAsync(Selection, ct)).Success);
        Assert.Equal(first.AttemptKey, (await cart.LeerAsync(ct)).AttemptKey);
        Assert.Single(await db.CartItems.ToListAsync(ct));
        data.Public.Item = data.Public.Item! with { Item = data.Public.Item.Item with { Price = 7m } };
        Assert.Equal(14m, (await cart.LeerAsync(ct)).TotalAmount);
        data.Public.Item = null;
        var unavailable = await cart.LeerAsync(ct); Assert.Null(unavailable.TotalAmount); Assert.False(unavailable.Lines.Single().Available);
        Assert.Equal("Artículo no disponible", unavailable.Lines.Single().ProductName);
    }

    [Theory]
    [InlineData(0)] [InlineData(-1)] [InlineData(1000)]
    public async Task Cantidad_fuera_de_limites_no_crea_carrito(int quantity)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct);
        Assert.False((await Cart(db, data).ElegirAsync(Selection with { Quantity = quantity }, ct)).Success);
        Assert.False(await db.Carts.AnyAsync(ct));
    }

    [Fact]
    public async Task Consulta_y_mutacion_no_acceden_al_carrito_de_otro_cliente()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var own = Cart(db, data); await own.ElegirAsync(Selection, ct);
        var selected = await own.LeerAsync(ct); var foreign = Cart(db, data, Guid.CreateVersion7());
        Assert.Empty((await foreign.LeerAsync(ct)).Lines);
        Assert.False((await foreign.CambiarCantidadAsync(selected.Lines.Single().LineKey, 0, ct)).Success);
        Assert.False((await foreign.ConfirmarAsync(selected.AttemptKey, selected.ReviewToken, ct)).Creado);
        Assert.Single((await own.LeerAsync(ct)).Lines);
    }

    [Fact]
    public async Task Cambiar_carrito_invalida_confirmacion_y_cero_retira_sin_consumir_numero()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data); await cart.ElegirAsync(Selection, ct);
        var first = await cart.LeerAsync(ct); var line = first.Lines.Single();
        Assert.True((await cart.CambiarCantidadAsync(line.LineKey, 3, ct)).Success);
        Assert.NotEqual(first.AttemptKey, (await cart.LeerAsync(ct)).AttemptKey);
        Assert.Equal(MotivoDeNoCreacion.CarritoModificado, (await cart.ConfirmarAsync(first.AttemptKey, first.ReviewToken, ct)).Motivo);
        Assert.True((await cart.CambiarCantidadAsync(line.LineKey, 0, ct)).Success);
        Assert.Empty((await cart.LeerAsync(ct)).Lines);
        Assert.False(await db.Orders.AnyAsync(ct)); Assert.False(await db.OrderSeries.AnyAsync(ct));
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public async Task Compra_directa_rechaza_producto_oculto_o_inactivo_aunque_su_variante_siga_activa(bool hidden)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); data.Catalog.Publicado = !hidden; data.Catalog.ProductoActivo = hidden;
        var result = await Creator(db, data).CrearAsync(data.Owner, [new(data.Item, 1)], ct);
        Assert.Equal(MotivoDeNoCreacion.ItemNoVendible, result.Motivo);
        Assert.False(await db.Orders.AnyAsync(ct)); Assert.False(await db.OrderSeries.AnyAsync(ct));
    }

    [Fact]
    public async Task Confirmar_vacia_carrito_y_repetir_recupera_pedido_y_precio_congelado()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data); await cart.ElegirAsync(Selection, ct);
        var selection = await cart.LeerAsync(ct);
        var first = await cart.ConfirmarAsync(selection.AttemptKey, selection.ReviewToken, ct);
        Assert.True(first.Creado); Assert.Equal(8m, first.TotalAmount);
        Assert.Empty((await cart.LeerAsync(ct)).Lines);
        data.Catalog.Con(data.Item, true, 99m);
        var retry = await cart.ConfirmarAsync(selection.AttemptKey, selection.ReviewToken, ct);
        Assert.Equal(first, retry); Assert.Single(await db.Orders.ToListAsync(ct));
        var order = await db.Orders.SingleAsync(ct); Assert.Equal(selection.AttemptKey, order.CheckoutRequestId);
        Assert.Single(await db.OrderLines.ToListAsync(ct)); Assert.Equal(4m, (await db.OrderLines.SingleAsync(ct)).UnitPrice);
    }

    [Fact]
    public async Task Revision_se_recomprueba_en_el_creador_y_no_solo_en_el_endpoint()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data); await cart.ElegirAsync(Selection, ct);
        var old = await cart.LeerAsync(ct); var id = (await db.Carts.SingleAsync(ct)).CartId;
        await cart.CambiarCantidadAsync(old.Lines.Single().LineKey, 4, ct);
        var refused = await Creator(db, data).CrearAsync(data.Owner, [new(data.Item, 2)], ct, new(id, old.AttemptKey, old.ReviewToken));
        Assert.Equal(MotivoDeNoCreacion.CarritoModificado, refused.Motivo);
        var current = await cart.LeerAsync(ct);
        var forged = await Creator(db, data).CrearAsync(data.Owner, [new(data.Item, 99)], ct, new(id, current.AttemptKey, current.ReviewToken));
        Assert.Equal(MotivoDeNoCreacion.CarritoModificado, forged.Motivo);
        Assert.False(await db.Orders.AnyAsync(ct)); Assert.False(await db.OrderSeries.AnyAsync(ct));
    }

    [Fact]
    public async Task Precio_cambiado_exige_revisar_sin_borrar_carrito_ni_consumir_serie()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data); await cart.ElegirAsync(Selection, ct);
        var before = await cart.LeerAsync(ct); data.Catalog.Con(data.Item, true, 6m);
        var rejected = await cart.ConfirmarAsync(before.AttemptKey, before.ReviewToken, ct);
        Assert.Equal(MotivoDeNoCreacion.PreciosCambiados, rejected.Motivo);
        Assert.Single((await cart.LeerAsync(ct)).Lines); Assert.False(await db.OrderSeries.AnyAsync(ct));
        data.Public.Item = new("cuaderno", (await data.Catalog.ObtenerItemAsync(data.Item, ct))!);
        var revised = await cart.LeerAsync(ct);
        var result = await cart.ConfirmarAsync(revised.AttemptKey, revised.ReviewToken, ct);
        Assert.True(result.Creado); Assert.Equal(12m, result.TotalAmount);
    }

    [Theory]
    [InlineData("UPDATE sales.orders SET checkout_request_id = gen_random_uuid() WHERE checkout_request_id IS NOT NULL")]
    [InlineData("DELETE FROM sales.orders WHERE checkout_request_id IS NOT NULL")]
    public async Task SQL_no_reescribe_ni_borra_una_confirmacion(string sql)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data); await cart.ElegirAsync(Selection, ct);
        var selected = await cart.LeerAsync(ct);
        Assert.True((await cart.ConfirmarAsync(selected.AttemptKey, selected.ReviewToken, ct)).Creado);
        var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql, ct));
        Assert.Equal("23514", error.SqlState);
    }

    [Fact]
    public async Task Dos_confirmaciones_simultaneas_con_CORE_real_crean_un_solo_pedido_y_un_pool_de_uno_tambien_funciona()
    {
        var ct = TestContext.Current.CancellationToken;
        await fixture.EnBasePropiaConMonedaAcreditadaAsync(async connection =>
        {
            SalesDbContext Db(string c) => new(new DbContextOptionsBuilder<SalesDbContext>().UseNpgsql(c).Options,
                new NodeIdentity("principal"), Clock);
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { [NodeIdentity.SettingKey] = "principal" }).Build();
            ServiceProvider Core(string c)
            {
                var services = new ServiceCollection(); services.AddLogging();
                services.AddCoreEssentials(config, c); services.AddCoreAuthentication();
                return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
            }
            IAutoridadDeMoneda Money(IServiceProvider scope) => new AutoridadDeMonedaDeCore(
                scope.GetRequiredService<IInstallationCurrencyAuthority>(), scope.GetRequiredService<IInstallationCurrencyTransactionalAuthority>(),
                NullLogger<AutoridadDeMonedaDeCore>.Instance);
            var pool = new NpgsqlConnectionStringBuilder(connection) { MaxPoolSize = 2, Timeout = 8, ApplicationName = "carrito-dos-conexiones" }.ConnectionString;
            await using var core = Core(pool);
            Datos data; CarritoPropio review;
            await using (var db = Db(pool))
            {
                data = await Seed(db, ct);
                await using var scope = core.CreateAsyncScope(); var money = Money(scope.ServiceProvider);
                var cart = new CarritoDeCliente(db, new Cliente(data.Owner), data.Public, money, Creator(db, data, money));
                await cart.ElegirAsync(Selection, ct); review = await cart.LeerAsync(ct);
            }
            var reached = 0; var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            async Task Rendezvous(CancellationToken token)
            {
                if (Interlocked.Increment(ref reached) == 2) both.TrySetResult();
                await both.Task.WaitAsync(TimeSpan.FromSeconds(15), token);
            }
            async Task<ResultadoDeCreacion> Confirm()
            {
                await using var db = Db(pool); await using var scope = core.CreateAsyncScope();
                var money = new MonedaSincronizada(Money(scope.ServiceProvider), Rendezvous);
                var cart = new CarritoDeCliente(db, new Cliente(data.Owner), data.Public, money, Creator(db, data, money));
                return await cart.ConfirmarAsync(review.AttemptKey, review.ReviewToken, ct);
            }
            var results = await Task.WhenAll(Confirm(), Confirm());
            Assert.All(results, r => Assert.True(r.Creado)); Assert.Equal(results[0], results[1]);
            await using (var db = Db(pool))
            {
                Assert.Equal(1, await db.Orders.CountAsync(ct)); Assert.Equal(0, await db.CartItems.CountAsync(ct));
                Assert.Equal(1, (await db.OrderSeries.SingleAsync(ct)).LastNumber);
            }
            var single = new NpgsqlConnectionStringBuilder(connection) { MaxPoolSize = 1, Timeout = 5, ApplicationName = "carrito-una-conexion" }.ConnectionString;
            await using var oneCore = Core(single); await using var oneScope = oneCore.CreateAsyncScope();
            await using var oneDb = Db(single); var oneMoney = Money(oneScope.ServiceProvider);
            var next = new CarritoDeCliente(oneDb, new Cliente(data.Owner), data.Public, oneMoney, Creator(oneDb, data, oneMoney));
            await next.ElegirAsync(Selection, ct); var newReview = await next.LeerAsync(ct);
            Assert.True((await next.ConfirmarAsync(newReview.AttemptKey, newReview.ReviewToken, ct)).Creado);
            Assert.Equal(2, await oneDb.Orders.CountAsync(ct));
        }, ct);
    }
    private sealed class MonedaSincronizada(IAutoridadDeMoneda inner, Func<CancellationToken, Task> before) : IAutoridadDeMoneda
    {
        public async Task<LecturaDeMonedaDeVenta> MonedaDeVentaAsync(CancellationToken ct)
        {
            var result = await inner.MonedaDeVentaAsync(ct); await before(ct); return result;
        }
        public Task<LecturaDeMonedaDeVenta> LeerEnTransaccionAsync(DbTransaction transaction, CancellationToken ct)
            => inner.LeerEnTransaccionAsync(transaction, ct);
    }

    [Fact]
    public async Task Producto_a_consultar_no_entra_y_cero_si_entra()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = fixture.NuevoContexto(Clock); await using var tx = await db.Database.BeginTransactionAsync(ct);
        var data = await Seed(db, ct); var cart = Cart(db, data);
        data.Public.Item = data.Public.Item! with { Item = data.Public.Item.Item with { Price = null } };
        Assert.False((await cart.ElegirAsync(Selection, ct)).Success);
        data.Public.Item = data.Public.Item with { Item = data.Public.Item.Item with { Price = 0 } };
        Assert.True((await cart.ElegirAsync(Selection, ct)).Success);
        Assert.Equal(0m, (await cart.LeerAsync(ct)).TotalAmount);
    }
}
