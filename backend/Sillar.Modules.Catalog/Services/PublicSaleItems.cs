using Microsoft.EntityFrameworkCore;
using Sillar.Modules.Catalog.Contracts;
using Sillar.Modules.Catalog.Data;
using Sillar.Modules.Catalog.Domain;

namespace Sillar.Modules.Catalog.Services;

internal sealed class PublicSaleItems(CatalogDbContext db) : IPublicSaleItems
{
    private IQueryable<ProductItem> Published => db.ProductItems.AsNoTracking()
        .Where(x => x.IsActive && x.Product!.IsActive && x.Product.IsPublic);

    public Task<PublicSaleItem?> ResolveAsync(string productSlug, string? variantValue, CancellationToken ct)
        => Read(Published.Where(x => x.Product!.Slug == productSlug && x.VariantValue == variantValue), ct);
    public Task<PublicSaleItem?> ReadAsync(Guid itemId, CancellationToken ct)
        => Read(Published.Where(x => x.Id == itemId), ct);
    private static Task<PublicSaleItem?> Read(IQueryable<ProductItem> query, CancellationToken ct)
        => query.Select(x => new PublicSaleItem(x.Product!.Slug,
            new ItemSnapshot(x.Id, x.ProductId, x.Product.Name, x.VariantValue, x.Code, x.Barcode,
                x.PriceOverride ?? x.Product.ListPrice, x.Product.SaleUnit))).SingleOrDefaultAsync(ct);
}
