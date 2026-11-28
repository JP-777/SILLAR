using Microsoft.EntityFrameworkCore;
using Sillar.Core.Contracts;
using Sillar.Modules.Catalog.Contracts;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;

namespace Sillar.Modules.Sales.Pedidos;

/// <summary>Una selección persistente por cuenta; nunca confía en precios enviados por el cliente.</summary>
internal sealed class CarritoDeCliente(SalesDbContext db, ICurrentCustomer current,
    IPublicSaleItems catalog, IAutoridadDeMoneda currency, CreadorDePedidos orders)
{
    private Guid Customer() => current.CustomerId
        ?? throw new ModuleAccessDeniedException(401, "Entra con tu cuenta para consultar tu carrito.");

    public async Task<CarritoPropio> LeerAsync(CancellationToken ct)
    {
        var owner = Customer();
        // Se suelta la conexión de M03 antes de consultar las autoridades de M01 y CORE.
        var snapshot = await (from cart in db.Carts.AsNoTracking()
                              join item in db.CartItems.AsNoTracking() on cart.CartId equals item.CartId into items
                              where cart.CustomerId == owner
                              select new { cart.CheckoutKey, Items = items.OrderBy(x => x.CartItemId).ToList() })
            .SingleOrDefaultAsync(ct);
        var monetary = await currency.MonedaDeVentaAsync(ct);
        var code = monetary.Estado == EstadoDeMonedaDeVenta.Acreditada && CurrencyCode.TieneFormaIso(monetary.Codigo) ? monetary.Codigo : null;
        var lines = new List<LineaDeCarrito>();
        var reviewed = new List<(ItemSnapshot Item, int Cantidad)>();
        if (snapshot is not null)
            foreach (var line in snapshot.Items)
            {
                var product = await catalog.ReadAsync(line.ItemId, ct);
                if (product is not null) reviewed.Add((product.Item, line.Quantity));
                lines.Add(new(line.CartItemId, product?.ProductSlug, product?.Item.ProductName ?? "Artículo no disponible",
                    product?.Item.VariantValue, line.Quantity, product?.Item.Price, product?.Item.Price is not null));
            }
        var token = snapshot is not null && code is not null && lines.All(x => x.Available)
            ? RevisionDeCarrito.Calcular(snapshot.CheckoutKey, code, reviewed) : null;
        return new(snapshot?.CheckoutKey ?? Guid.Empty, code, token, lines,
            code is not null && lines.All(x => x.Available) ? lines.Sum(x => x.Quantity * x.UnitPrice!.Value) : null);
    }

    public async Task<ResultadoDeGestion> ElegirAsync(SeleccionDeCarrito selection, CancellationToken ct)
    {
        var owner = Customer();
        if (selection.Quantity is < 1 or > 999 || string.IsNullOrWhiteSpace(selection.ProductSlug)
            || selection.ProductSlug.Length > 300 || selection.VariantValue?.Length > 300)
            return new(false, "Elige un producto y una cantidad de 1 a 999 unidades.");
        // Resolver antes de abrir la transacción: no se retiene una conexión al pedir otra.
        var product = await catalog.ResolveAsync(selection.ProductSlug, selection.VariantValue, ct);
        if (product is null) return new(false, "Esa presentación ya no está publicada. Vuelve al catálogo y elige otra.");
        if (product.Item.Price is null) return new(false, "Ese artículo se consulta por solicitud y no se compra en línea.");
        await using var tx = await TransaccionDeOperacion.AbrirSiHaceFaltaAsync(db, ct);
        var key = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO sales.carts (customer_id, checkout_key) VALUES ({owner}, {key})
            ON CONFLICT (customer_id) DO NOTHING
            """, ct);
        var cart = await BloquearAsync(owner, ct);
        var existing = await db.CartItems.SingleOrDefaultAsync(x => x.CartId == cart.CartId && x.ItemId == product.Item.ItemId, ct);
        if (existing is not null && existing.Quantity == selection.Quantity) { await tx.CompletarAsync(ct); return new(true); }
        if (existing is null)
        {
            if (await db.CartItems.CountAsync(x => x.CartId == cart.CartId, ct) >= 100)
                return new(false, "El carrito admite hasta cien artículos distintos. Retira uno antes de añadir otro.");
            db.CartItems.Add(new CartItem { CartId = cart.CartId, ItemId = product.Item.ItemId, Quantity = selection.Quantity });
        }
        else existing.Quantity = selection.Quantity;
        cart.CheckoutKey = Guid.NewGuid();
        await db.SaveChangesAsync(ct); await tx.CompletarAsync(ct);
        return new(true);
    }

    public async Task<ResultadoDeGestion> CambiarCantidadAsync(int lineKey, int quantity, CancellationToken ct)
    {
        var owner = Customer();
        if (quantity is < 0 or > 999) return new(false, "La cantidad debe estar entre 0 y 999; cero retira el artículo.");
        await using var tx = await TransaccionDeOperacion.AbrirSiHaceFaltaAsync(db, ct);
        if (!await db.Carts.AnyAsync(x => x.CustomerId == owner, ct)) return new(false, "El carrito está vacío.");
        var cart = await BloquearAsync(owner, ct);
        var item = await db.CartItems.SingleOrDefaultAsync(x => x.CartId == cart.CartId && x.CartItemId == lineKey, ct);
        if (item is null) return new(false, "Ese artículo ya no está en tu carrito. Actualiza la página.");
        if (item.Quantity == quantity) { await tx.CompletarAsync(ct); return new(true); }
        if (quantity == 0) db.CartItems.Remove(item); else item.Quantity = quantity;
        cart.CheckoutKey = Guid.NewGuid();
        await db.SaveChangesAsync(ct); await tx.CompletarAsync(ct); return new(true);
    }

    public async Task<ResultadoDeCreacion> ConfirmarAsync(Guid attemptKey, string? reviewToken, CancellationToken ct)
    {
        var owner = Customer();
        if (attemptKey == Guid.Empty) return ResultadoDeCreacion.Rechaza(MotivoDeNoCreacion.SinLineas);
        var prior = await db.Orders.AsNoTracking().SingleOrDefaultAsync(x => x.CustomerId == owner && x.CheckoutRequestId == attemptKey, ct);
        if (prior is not null) return new(prior.OrderCode, prior.TotalAmount, prior.PaymentDueAt, MotivoDeNoCreacion.Ninguno);
        var cart = await db.Carts.AsNoTracking().Where(x => x.CustomerId == owner && x.CheckoutKey == attemptKey)
            .Select(x => new { x.CartId, Lines = db.CartItems.Where(i => i.CartId == x.CartId)
                .Select(i => new LineaPedida(i.ItemId, i.Quantity)).ToArray() }).AsSingleQuery().SingleOrDefaultAsync(ct);
        if (cart is null)
        {
            // El primer intento pudo confirmar entre la lectura del pedido y la del carrito.
            prior = await db.Orders.AsNoTracking().SingleOrDefaultAsync(x => x.CustomerId == owner && x.CheckoutRequestId == attemptKey, ct);
            return prior is null ? ResultadoDeCreacion.Rechaza(MotivoDeNoCreacion.CarritoModificado)
                : new(prior.OrderCode, prior.TotalAmount, prior.PaymentDueAt, MotivoDeNoCreacion.Ninguno);
        }
        var lines = cart.Lines;
        // El creador vuelve a bloquear y comprobar la clave después del preflight de moneda.
        return await orders.CrearAsync(owner, lines, ct, new IntentoDeCarrito(cart.CartId, attemptKey, reviewToken));
    }

    private async Task<Cart> BloquearAsync(Guid owner, CancellationToken ct)
    {
        var actual = await db.Carts.FromSqlInterpolated($"SELECT * FROM sales.carts WHERE customer_id = {owner} FOR UPDATE")
            .AsNoTracking().SingleAsync(ct);
        var tracked = db.Carts.Local.SingleOrDefault(x => x.CartId == actual.CartId);
        if (tracked is not null)
        {
            if (db.Entry(tracked).State != EntityState.Unchanged)
                throw new InvalidOperationException("El carrito tiene cambios pendientes antes de bloquearlo.");
            db.Entry(tracked).CurrentValues.SetValues(actual); return tracked;
        }
        db.Attach(actual); return actual;
    }
}
internal sealed record IntentoDeCarrito(int CartId, Guid Key, string? ReviewToken);
