namespace Sillar.Modules.Catalog.Contracts;

/// <summary>Selecciones publicadas, resueltas por M01 sin exponer su esquema al comprador.</summary>
public interface IPublicSaleItems
{
    Task<PublicSaleItem?> ResolveAsync(string productSlug, string? variantValue, CancellationToken cancellationToken);
    Task<PublicSaleItem?> ReadAsync(Guid itemId, CancellationToken cancellationToken);
}
/// <summary>El precio es una observación; la creación del pedido vuelve a consultarlo.</summary>
public sealed record PublicSaleItem(string ProductSlug, ItemSnapshot Item);
