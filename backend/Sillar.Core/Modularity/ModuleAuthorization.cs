using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sillar.Core.Authentication;
using Sillar.Core.Contracts;
using Sillar.Core.Data;
using Sillar.Shared.Replication;

namespace Sillar.Core.Modularity;

/// <summary>Permisos locales: catálogo del módulo, disponibilidad, sesión actual y excepción por persona.</summary>
internal sealed class ModuleAuthorization(CoreDbContext database, DeclaredModules declared,
    IModuleRegistry registry, AdminSessionAuthority session, CurrentAdmin current,
    NodeIdentity node, TimeProvider clock) : IModuleAuthorization
{
    public Task<AuthorizedAdmin> RequireAsync(string moduleCode, string operationCode, CancellationToken ct)
        => RequireUsingAsync(database, session, moduleCode, operationCode, ct);

    public async Task<AuthorizedAdmin> RequireInTransactionAsync(string moduleCode, string operationCode,
        DbTransaction transaction, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ct.ThrowIfCancellationRequested();
        var connection = transaction.Connection;
        if (connection is not NpgsqlConnection || connection.State != ConnectionState.Open)
            throw new ModuleAccessDeniedException(503, "No se pudo comprobar el permiso: la transacción ya no está disponible.");
        var configured = database.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(configured))
            throw new ModuleAccessDeniedException(503, "No se pudo comprobar la base de permisos de esta instalación.");
        var expected = new NpgsqlConnectionStringBuilder(configured);
        var received = new NpgsqlConnectionStringBuilder(connection.ConnectionString);
        if (expected.Host != received.Host || expected.Port != received.Port || expected.Database != received.Database)
            throw new ModuleAccessDeniedException(503, "La transacción no pertenece a la base de permisos de esta instalación.");

        // El contexto temporal nunca abre otra conexión, ni confirma, deshace o cierra la ajena.
        await using var borrowed = new CoreDbContext(CoreDataServiceExtensions.BuildOptions(connection), node, clock);
        borrowed.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        borrowed.Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        await borrowed.Database.UseTransactionAsync(transaction, ct);
        var isolation = await borrowed.Database.SqlQueryRaw<string>(
            "SELECT current_setting('transaction_isolation') AS \"Value\"").SingleAsync(ct);
        if (isolation != "read committed")
            throw new ModuleAccessDeniedException(503, "El permiso necesita una lectura actual después de esperar el bloqueo; la transacción debe usar Read Committed.");
        return await RequireUsingAsync(borrowed, new AdminSessionAuthority(borrowed, current, clock), moduleCode, operationCode, ct);
    }

    private async Task<AuthorizedAdmin> RequireUsingAsync(CoreDbContext data, AdminSessionAuthority authority,
        string moduleCode, string operationCode, CancellationToken ct)
    {
        var module = declared.Modules.SingleOrDefault(m => m.Code == moduleCode);
        var operation = module?.Operations.SingleOrDefault(o => o.Code == operationCode);
        if (module is null || operation is null || !registry.IsActive(moduleCode)
            || !await ModuleLicensing.IsLicensedAsync(data, moduleCode, ct)
            || !await data.Modules.AnyAsync(m => m.Code == moduleCode && m.Activation != null && m.Activation.IsActive, ct))
            throw new ModuleAccessDeniedException(404, "La operación no está disponible.");
        var actor = await authority.RequireAsync(operation.MinimumRole, ct);
        var permission = await data.ModuleOperationPermissions.AsNoTracking()
            .Where(p => p.AdminUserId == actor.LocalId && p.ModuleCode == moduleCode && p.OperationCode == operationCode)
            .Select(p => (bool?)p.Allowed).SingleOrDefaultAsync(ct);
        if (permission == false)
            throw new ModuleAccessDeniedException(403, "Tu cuenta no tiene permiso para realizar esta operación.");
        return actor;
    }
}
