using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Modules.Assistant.Data;
using Sillar.Shared.Modularity;
using Sillar.Shared.Replication;
using Sillar.Core.Contracts;
using Sillar.Modules.Assistant.Web;
using Sillar.Shared.Data.Modularity;

namespace Sillar.Modules.Assistant;

/// <summary>
/// M12 — Asistente y conocimiento editorial. Preparado para el descubrimiento modular.
/// Declara sus migraciones propias de assistant. Incluye FAQ local y edición de respuestas del MVP WEB.
/// </summary>
public sealed class AssistantModule : IModule, IModuleMigrations
{
    private static readonly MigracionesDeContexto<AssistantDbContext> Migraciones = new(
        cs => new AssistantDbContext(PersistenciaDeModulo.Opciones<AssistantDbContext>(
            cs, AssistantDbContext.Schema, AssistantDbContext.MigrationsHistoryTable)),
        AssistantDbContext.MigrationsHistoryTable);
    public string MigrationsHistoryTable => Migraciones.MigrationsHistoryTable;
    public IReadOnlyList<string> KnownMigrations(string connectionString) => Migraciones.KnownMigrations(connectionString);
    public Task<IReadOnlyList<string>> AppliedMigrationsAsync(string connectionString, CancellationToken ct) => Migraciones.AppliedMigrationsAsync(connectionString, ct);
    public Task ApplyMigrationsAsync(string connectionString, CancellationToken ct) => Migraciones.ApplyMigrationsAsync(connectionString, ct);

    public const string ModuleCode = "assistant";
    public string Code => ModuleCode;
    public string? Schema => AssistantDbContext.Schema;
    public string DisplayName => "Asistente y conocimiento";
    public string Description =>
        "Preguntas frecuentes respaldadas por artículos publicados y administración editorial versionada.";
    public string Version => "1.0.0";
    public IReadOnlyList<ModuleOperation> Operations => [new("read", "Consultar preguntas", AdminRole.Editor), new("edit", "Editar respuestas", AdminRole.Editor), new("publish", "Publicar y retirar respuestas", AdminRole.Admin)];
    public int DisplayOrder => 120;
    public string[] HardDependencies => ["core"];
    public string[] SoftDependencies => [];

    /// <summary>
    /// Registra la persistencia y las operaciones editoriales del MVP WEB.
    /// El host aporta la identidad de instalación leída de CORE.
    /// No inventa ni acepta identidad mediante encabezados de una petición.
    /// </summary>
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("M12 requiere ConnectionStrings:Default del host.");

        services.TryAddNodeIdentity(configuration);
        services.AddDbContext<AssistantDbContext>(options => options.UseNpgsql(connectionString,
            pg => pg.MigrationsHistoryTable(AssistantDbContext.MigrationsHistoryTable, AssistantDbContext.Schema)));
        services.AddScoped<AsistenteWeb>();
    }

    /// <summary>
    /// Monta la ayuda pública y su panel editorial cuando el host ha comprobado
    /// licencia y activación. Cada operación administrativa exige permisos de CORE.
    /// </summary>
    public void MapEndpoints(IEndpointRouteBuilder endpoints) => endpoints.MapAsistenteWeb();
}
