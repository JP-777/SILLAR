using Microsoft.EntityFrameworkCore.Design;
using Sillar.Shared.Configuration;
using Sillar.Shared.Data.Modularity;

namespace Sillar.Modules.Assistant.Data;

/// <summary>Permite migrar M12 con las herramientas EF sin activar ni arrancar el host.</summary>
public sealed class AssistantDbContextFactory : IDesignTimeDbContextFactory<AssistantDbContext>
{
    public AssistantDbContext CreateDbContext(string[] args)
    {
        DotEnv.Load();
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Falta ConnectionStrings__Default para migrar el Asistente.");
        return new AssistantDbContext(PersistenciaDeModulo.Opciones<AssistantDbContext>(
            connection, AssistantDbContext.Schema, AssistantDbContext.MigrationsHistoryTable));
    }
}
