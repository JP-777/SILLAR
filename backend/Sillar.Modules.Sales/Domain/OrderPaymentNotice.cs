using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales.Domain;

/// <summary>Aviso del cliente, sin importe ni acreditación de cobro. Evidencia humana replicada e inmutable.</summary>
public sealed class OrderPaymentNotice : IReplicatedEntity
{
    public Guid OrderPaymentNoticeId { get; set; } = Guid.CreateVersion7();
    public Guid OrderId { get; set; }
    public Guid RequestId { get; set; }
    public string? Reference { get; set; }
    public DateTimeOffset ReportedAt { get; set; }
    public bool WasLate { get; set; }
    public required string ReportedByName { get; set; }
    public int ReportedByCustomerAccountLocalId { get; set; }
    public required string ReportedByCustomerAccountHomeNode { get; set; }
    public string OriginNode { get; set; } = string.Empty;
    public long RowVersion { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
