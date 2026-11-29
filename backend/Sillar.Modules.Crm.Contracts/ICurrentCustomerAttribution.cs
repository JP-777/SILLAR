using System.Data.Common;

namespace Sillar.Modules.Crm.Contracts;

/// <summary>Autoría persistente de la cuenta actual, leída al actuar y sin datos de autenticación.</summary>
public interface ICurrentCustomerAttribution
{
    /// <summary>Null si la sesión no identifica una ficha activa con cuenta local.</summary>
    Task<CustomerAttribution?> ReadAsync(CancellationToken cancellationToken);

    /// <summary>Relee después del bloqueo sin abrir otra conexión ni apropiarse de la transacción.</summary>
    Task<CustomerAttribution?> ReadInTransactionAsync(DbTransaction transaction, CancellationToken cancellationToken);
}

/// <summary>Fotografía humana: el nodo pertenece a la cuenta, no a la ficha replicada.</summary>
public sealed record CustomerAttribution(Guid CustomerId, int AccountLocalId,
    string DisplayName, string HomeNode, bool EmailVerified);
