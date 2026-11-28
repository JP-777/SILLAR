using System.Security.Cryptography;
using System.Text.Json;
using Sillar.Modules.Catalog.Contracts;

namespace Sillar.Modules.Sales.Pedidos;

/// <summary>Compara la revisión mostrada con los datos de las autoridades, sin aceptar precios del navegador.</summary>
internal static class RevisionDeCarrito
{
    public static string Calcular(Guid key, string? currency, IEnumerable<(ItemSnapshot Item, int Cantidad)> lines)
        => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        {
            Key = key, Currency = currency,
            Lines = lines.OrderBy(x => x.Item.ItemId).Select(x => new
            {
                x.Item.ItemId, x.Item.ProductName, x.Item.VariantValue, x.Item.SaleUnit,
                x.Item.Price, Quantity = x.Cantidad
            }).ToArray()
        })));
}
