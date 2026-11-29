namespace Sillar.Modules.Sales.Domain;

/// <summary>Configuración local de compra. No se replica ni recibe referencias de pedidos.</summary>
public sealed class CheckoutSettings
{
    public int Id { get; set; } = 1;
    public int PaymentDueHours { get; set; } = 48;
    public string? YapePhone { get; set; }
    public string? YapeHolder { get; set; }
    public string? PaymentInstructions { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
}
