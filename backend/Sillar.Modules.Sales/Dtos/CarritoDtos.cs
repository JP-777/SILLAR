namespace Sillar.Modules.Sales.Dtos;

public sealed record SeleccionDeCarrito(string ProductSlug, string? VariantValue, int Quantity);
public sealed record CantidadDeCarrito(int Quantity);
public sealed record ConfirmarCarrito(Guid AttemptKey, string? ReviewToken);
public sealed record LineaDeCarrito(int LineKey, string? ProductSlug, string ProductName, string? VariantValue,
    int Quantity, decimal? UnitPrice, bool Available);
public sealed record CarritoPropio(Guid AttemptKey, string? CurrencyCode, string? ReviewToken,
    IReadOnlyList<LineaDeCarrito> Lines, decimal? TotalAmount);
