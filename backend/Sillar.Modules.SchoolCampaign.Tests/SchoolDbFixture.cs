using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Sillar.Core;
using Sillar.Modules.Catalog;
using Sillar.Shared.Configuration;

namespace Sillar.Modules.SchoolCampaign.Tests;

// Cada ejecución posee su base. Nunca se borra la base recibida del entorno.
public sealed class SchoolDbFixture : IAsyncLifetime
{
    private readonly string nombre = $"sillar_verify_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Environment.ProcessId}";
    private string mantenimiento = "";
    private bool creada;
    public string ConnectionString { get; private set; } = "";
    public ServiceProvider Services { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        DotEnv.Load();
        var entrada = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? throw new InvalidOperationException("Falta la conexión PostgreSQL para las pruebas físicas de M18."));
        if (entrada.Host is not ("127.0.0.1" or "localhost" or "::1"))
            throw new InvalidOperationException("M18 solo crea su base de pruebas en PostgreSQL local.");
        mantenimiento = new NpgsqlConnectionStringBuilder(entrada.ConnectionString) { Database = "postgres", Pooling = false }.ConnectionString;
        ConnectionString = new NpgsqlConnectionStringBuilder(entrada.ConnectionString) { Database = nombre, Pooling = false }.ConnectionString;
        await using var conexion = new NpgsqlConnection(mantenimiento);
        await conexion.OpenAsync();
        // CREATE sin IF NOT EXISTS: una colisión nunca otorga propiedad para eliminarla.
        await using var crear = new NpgsqlCommand($"CREATE DATABASE \"{nombre}\"", conexion);
        await crear.ExecuteNonQueryAsync();
        creada = true;
        try
        {
            await new CoreModule().ApplyMigrationsAsync(ConnectionString, CancellationToken.None);
            await new CatalogModule().ApplyMigrationsAsync(ConnectionString, CancellationToken.None);
            await new SchoolCampaignModule().ApplyMigrationsAsync(ConnectionString, CancellationToken.None);
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = ConnectionString,
                ["Sillar:Node:Code"] = "prueba-m18"
            }).Build();
            var services = new ServiceCollection().AddSingleton(TimeProvider.System);
            new CatalogModule().RegisterServices(services, config);
            Services = services.BuildServiceProvider();
        }
        catch { await DisposeAsync(); throw; }
    }

    public SchoolDbContext Open() => new(new DbContextOptionsBuilder<SchoolDbContext>()
        .UseNpgsql(ConnectionString, o => o.MigrationsHistoryTable(SchoolDbContext.History, SchoolDbContext.Schema)).Options);

    public async ValueTask DisposeAsync()
    {
        if (Services is not null) await Services.DisposeAsync();
        if (!creada) return;
        await using var conexion = new NpgsqlConnection(mantenimiento);
        await conexion.OpenAsync();
        await using var borrar = new NpgsqlCommand($"DROP DATABASE \"{nombre}\" WITH (FORCE)", conexion);
        await borrar.ExecuteNonQueryAsync();
        creada = false;
    }
}
