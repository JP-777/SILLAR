using Microsoft.EntityFrameworkCore;
using Sillar.Modules.Catalog.Data;
using Sillar.Modules.Catalog.Domain;
using Sillar.Modules.Catalog.Services;
using Sillar.Shared.Configuration;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Catalog.Tests;

public sealed class PublicSaleItemsPostgresTests
{
    [Fact]
    public async Task Seleccion_publicada_exige_padre_y_variante_activos_y_conserva_cero()
    {
        var ct = TestContext.Current.CancellationToken;
        DotEnv.Load();
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? throw new InvalidOperationException("La prueba de selección publicada requiere PostgreSQL.");
        await using var db = new CatalogDbContext(new DbContextOptionsBuilder<CatalogDbContext>().UseNpgsql(connection).Options,
            new NodeIdentity("principal"), TimeProvider.System);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var product = new Product { Name = "Producto publicado", Slug = $"publicado-{Guid.NewGuid():N}", IsPublic = true, ListPrice = 12 };
        var item = new ProductItem { Product = product, VariantValue = "Azul", PriceOverride = 0 };
        db.Products.Add(product); db.ProductItems.Add(item); await db.SaveChangesAsync(ct);
        var reader = new PublicSaleItems(db);
        var selected = await reader.ResolveAsync(product.Slug, "Azul", ct);
        Assert.NotNull(selected); Assert.Equal(item.Id, selected.Item.ItemId); Assert.Equal(0m, selected.Item.Price);
        Assert.Equal(selected, await reader.ReadAsync(item.Id, ct));
        Assert.Null(await reader.ResolveAsync(product.Slug, "Rojo", ct));
        product.IsPublic = false; await db.SaveChangesAsync(ct);
        Assert.Null(await reader.ReadAsync(item.Id, ct)); Assert.Null(await reader.ResolveAsync(product.Slug, "Azul", ct));
        product.IsPublic = true; product.IsActive = false; await db.SaveChangesAsync(ct);
        Assert.Null(await reader.ReadAsync(item.Id, ct));
        product.IsActive = true; item.IsActive = false; await db.SaveChangesAsync(ct);
        Assert.Null(await reader.ReadAsync(item.Id, ct));
        item.IsActive = true; item.PriceOverride = null; product.ListPrice = null; await db.SaveChangesAsync(ct);
        Assert.Null((await reader.ReadAsync(item.Id, ct))!.Item.Price);
    }
}
