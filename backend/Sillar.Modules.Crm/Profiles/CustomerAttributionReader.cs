using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sillar.Core.Contracts;
using Sillar.Modules.Crm.Authentication;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Crm.Data;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Crm.Profiles;

internal sealed class CustomerAttributionReader(CrmDbContext db, CurrentCustomer current,
    NodeIdentity node, TimeProvider clock) : ICurrentCustomerAttribution
{
    public Task<CustomerAttribution?> ReadAsync(CancellationToken ct) => ReadUsingAsync(db, ct);

    public async Task<CustomerAttribution?> ReadInTransactionAsync(DbTransaction transaction, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        if (transaction.Connection is not NpgsqlConnection connection || connection.State != ConnectionState.Open)
            throw new ModuleAccessDeniedException(503, "No se pudo comprobar la cuenta: la transacción no está disponible.");
        var expected = new NpgsqlConnectionStringBuilder(db.Database.GetConnectionString());
        var received = new NpgsqlConnectionStringBuilder(connection.ConnectionString);
        if (expected.Host != received.Host || expected.Port != received.Port || expected.Database != received.Database)
            throw new ModuleAccessDeniedException(503, "La transacción no pertenece a la base de clientes de esta instalación.");
        var options = new DbContextOptionsBuilder<CrmDbContext>().UseNpgsql(connection).Options;
        await using var borrowed = new CrmDbContext(options, node, clock);
        borrowed.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        borrowed.Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        await borrowed.Database.UseTransactionAsync(transaction, ct);
        var isolation = await borrowed.Database.SqlQueryRaw<string>(
            "SELECT current_setting('transaction_isolation') AS \"Value\"").SingleAsync(ct);
        if (isolation != "read committed")
            throw new ModuleAccessDeniedException(503, "La cuenta necesita una lectura actual; la transacción debe usar Read Committed.");
        return await ReadUsingAsync(borrowed, ct);
    }

    private async Task<CustomerAttribution?> ReadUsingAsync(CrmDbContext data, CancellationToken ct)
    {
        if (current.CustomerId is not { } id || current.AccountId is not { } accountId
            || current.SessionId is not { } sessionId) return null;
        var now = clock.GetUtcNow();
        return await (from customer in data.Customers.AsNoTracking()
            join account in data.CustomerAccounts.AsNoTracking() on customer.CustomerId equals account.CustomerId
            join session in data.CustomerSessions.AsNoTracking() on account.CustomerAccountId equals session.CustomerAccountId
            where customer.CustomerId == id && customer.IsActive && account.CustomerAccountId == accountId
                && session.CustomerSessionId == sessionId && session.RevokedAt == null && session.ExpiresAt > now
                && account.CustomerAccountId > 0 && account.HomeNode.Trim() != "" && customer.FullName.Trim() != ""
            select new CustomerAttribution(customer.CustomerId, account.CustomerAccountId,
                customer.FullName, account.HomeNode, account.EmailVerifiedAt != null)).SingleOrDefaultAsync(ct);
    }
}
