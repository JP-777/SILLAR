namespace Sillar.Modules.Sales.Domain;

/// <summary>Hecho local de configuración con autoría congelada, confirmado junto al cambio.</summary>
public sealed class CheckoutSettingsChange
{
    public long Id { get; set; }
    public Guid Version { get; set; }
    public int PaymentDueHours { get; set; }
    public string? YapePhone { get; set; }
    public string? YapeHolder { get; set; }
    public string? PaymentInstructions { get; set; }
    public required string ActorName { get; set; }
    public int ActorLocalId { get; set; }
    public required string ActorHomeNode { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
}
