using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Core.Contracts;
using Sillar.Modules.Assistant.Data;
using Sillar.Modules.Assistant.Services;
using Sillar.Modules.Assistant.Web;
using Sillar.Shared.Modularity;

namespace Sillar.Modules.Assistant.Tests;

/// <summary>Composición WEB; la candidata editorial conserva sus propias pruebas de composición.</summary>
public sealed class ModuloAssistantPreparadoTests
{
    private static IConfiguration Configuracion(bool conConexion = true) => new ConfigurationBuilder()
        .AddInMemoryCollection(conConexion ? new Dictionary<string, string?> {
            ["ConnectionStrings:Default"] = "Host=127.0.0.1;Port=1;Database=no_abrir;Username=nadie;Password=no_abrir;Timeout=1"
        } : []).Build();

    private static ServiceCollection Servicios(bool conInstalacion = true, bool conAutoridad = true)
    {
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        if (conInstalacion) services.AddSingleton(new InstalacionDelAsistente(Guid.NewGuid()));
        if (conAutoridad) services.AddSingleton<IModuleAuthorization, AutoridadDenegada>();
        new AssistantModule().RegisterServices(services, Configuracion());
        return services;
    }

    [Fact]
    public void ImplementaContratoModularDeSillar()
    {
        IModule module = new AssistantModule();
        Assert.Equal("assistant", module.Code);
        Assert.Equal("assistant", module.Schema);
    }

    [Fact]
    public void DependeDeCoreSinInventarDependencias()
    {
        IModule module = new AssistantModule();
        Assert.Equal("core", Assert.Single(module.HardDependencies));
        Assert.Empty(module.SoftDependencies);
    }

    [Fact]
    public void MetadatosYOperacionesDescribenElProductoWeb()
    {
        var module = new AssistantModule();
        Assert.NotEmpty(module.DisplayName);
        Assert.InRange(module.Description.Length, 1, 300);
        Assert.Equal("1.0.0", module.Version);
        Assert.True(module.DisplayOrder > 0);
        Assert.Equal(new[] { "read", "edit", "publish" }, module.Operations.Select(x => x.Code));
    }

    [Fact]
    public void SinCadenaDeConexionNoRegistraModulo() => Assert.Throws<InvalidOperationException>(() =>
        new AssistantModule().RegisterServices(new ServiceCollection(), Configuracion(false)));

    [Fact]
    public void SinIdentidadPersistidaDelHostNoSeResuelveElServicio()
    {
        using var provider = Servicios(conInstalacion: false).BuildServiceProvider();
        using var scope = provider.CreateScope();
        var error = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AsistenteWeb>());
        Assert.Contains(nameof(InstalacionDelAsistente), error.Message);
    }

    [Fact]
    public void SinAutoridadCoreNoSeResuelveElServicio()
    {
        using var provider = Servicios(conAutoridad: false).BuildServiceProvider();
        using var scope = provider.CreateScope();
        var error = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<AsistenteWeb>());
        Assert.Contains(nameof(IModuleAuthorization), error.Message);
    }

    [Fact]
    public void RegistroConservaIdentidadYAutoridadDelHost()
    {
        var services = Servicios();
        var identity = services.Single(x => x.ServiceType == typeof(InstalacionDelAsistente)).ImplementationInstance;
        using var provider = services.BuildServiceProvider();
        Assert.Same(identity, provider.GetRequiredService<InstalacionDelAsistente>());
        Assert.Single(provider.GetServices<IModuleAuthorization>());
        Assert.IsType<AutoridadDenegada>(provider.GetRequiredService<IModuleAuthorization>());
    }

    [Fact]
    public void RegistraContextoYServicioWebPorAmbitoSinConectarBase()
    {
        using var provider = Servicios().BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        var db = first.ServiceProvider.GetRequiredService<AssistantDbContext>();
        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
        Assert.Same(db, first.ServiceProvider.GetRequiredService<AssistantDbContext>());
        Assert.NotSame(db, second.ServiceProvider.GetRequiredService<AssistantDbContext>());
        var service = first.ServiceProvider.GetRequiredService<AsistenteWeb>();
        Assert.Same(service, first.ServiceProvider.GetRequiredService<AsistenteWeb>());
        Assert.NotSame(service, second.ServiceProvider.GetRequiredService<AsistenteWeb>());
    }

    [Fact]
    public void NoFabricaIdentidadAuditoriaNiAutoridadYNoActivaLaCandidata()
    {
        var services = new ServiceCollection();
        new AssistantModule().RegisterServices(services, Configuracion());
        Assert.DoesNotContain(services, x => x.ServiceType == typeof(InstalacionDelAsistente));
        Assert.DoesNotContain(services, x => x.ServiceType == typeof(IModuleAuthorization));
        Assert.DoesNotContain(services, x => x.ServiceType == typeof(IAuditWriter));
        Assert.DoesNotContain(services, x => x.ServiceType == typeof(IAsyncPublishedFaqReader));
    }

    [Fact]
    public async Task LaLecturaAdministrativaRechazaAntesDeConsultarDatos()
        => await Rechaza("read", service => service.ListarAsync(true, CancellationToken.None));

    [Fact]
    public async Task GuardarRechazaEnLaOperacionAntesDeValidarOEscribir()
        => await Rechaza("edit", service => service.GuardarAsync(Guid.NewGuid(), new("Pregunta", "Respuesta", 0), CancellationToken.None));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PublicarYRetirarRechazanEnLaOperacion(bool retirar)
        => await Rechaza("publish", service => service.PublicarAsync(Guid.NewGuid(), 1, retirar, CancellationToken.None));

    [Fact]
    public void ElMapperWebRegistraSoloLasSieteRutasVigentes()
    {
        var builder = WebApplication.CreateBuilder();
        new AssistantModule().RegisterServices(builder.Services, Configuracion());
        using var app = builder.Build();
        new AssistantModule().MapEndpoints(app);
        var routes = ((IEndpointRouteBuilder)app).DataSources.SelectMany(x => x.Endpoints)
            .OfType<RouteEndpoint>().Select(x => x.RoutePattern.RawText).Order().ToArray();
        Assert.Equal(new[] {
            "/api/admin/assistant/articles/", "/api/admin/assistant/articles/{id:guid}",
            "/api/admin/assistant/articles/{id:guid}/publish", "/api/admin/assistant/articles/{id:guid}/withdraw",
            "/api/assistant/articles", "/api/assistant/articles/{id:guid}", "/api/assistant/faq"
        }.Order(), routes);
    }

    [Fact]
    public void NoPuedeMontarRutasSobreUnBuilderNulo()
        => Assert.Throws<ArgumentNullException>(() => new AssistantModule().MapEndpoints(null!));

    private static async Task Rechaza(string operation, Func<AsistenteWeb, Task> action)
    {
        using var provider = Servicios().BuildServiceProvider();
        using var scope = provider.CreateScope();
        var error = await Assert.ThrowsAsync<ModuleAccessDeniedException>(() => action(scope.ServiceProvider.GetRequiredService<AsistenteWeb>()));
        Assert.Equal(403, error.StatusCode);
        var authority = (AutoridadDenegada)provider.GetRequiredService<IModuleAuthorization>();
        Assert.Equal(("assistant", operation), Assert.Single(authority.Llamadas));
    }

    private sealed class AutoridadDenegada : IModuleAuthorization
    {
        public List<(string Modulo, string Operacion)> Llamadas { get; } = [];
        public Task<AuthorizedAdmin> RequireAsync(string moduleCode, string operationCode, CancellationToken cancellationToken)
        {
            Llamadas.Add((moduleCode, operationCode));
            throw new ModuleAccessDeniedException(403, "Permiso denegado en la prueba.");
        }
    }
}
