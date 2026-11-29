using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Core.Contracts;
using Sillar.Modules.Sales.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Endpoints;
using Sillar.Modules.Sales.Pedidos;
using Sillar.Shared.Data.Modularity;
using Sillar.Shared.Modularity;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales;

/// <summary>M03 — Ventas Online.</summary>
public sealed class SalesModule : IModule, IModuleMigrations
{
    /// <summary>Código del módulo, igual que su schema.</summary>
    public const string ModuleCode = "sales";

    /// <summary>Nombre de la cadena de conexión.</summary>
    public const string ConnectionStringName = "Default";

    /// <inheritdoc />
    public string Code => ModuleCode;

    /// <summary>
    /// Sus migraciones, para que el instalador las aplique sin conocer este
    /// módulo. El contexto se construye aquí, con la misma configuración que en
    /// tiempo de ejecución; el nodo y el reloj no intervienen al migrar.
    /// </summary>
    private static readonly MigracionesDeContexto<SalesDbContext> Migraciones = new(
        connectionString => new SalesDbContext(
            PersistenciaDeModulo.Opciones<SalesDbContext>(
                connectionString, SalesDbContext.Schema, SalesDbContext.MigrationsHistoryTable),
            new NodeIdentity(NodeIdentity.DefaultCode),
            TimeProvider.System),
        SalesDbContext.MigrationsHistoryTable);

    /// <inheritdoc />
    public string MigrationsHistoryTable => Migraciones.MigrationsHistoryTable;

    /// <inheritdoc />
    public IReadOnlyList<string> KnownMigrations(string connectionString)
        => Migraciones.KnownMigrations(connectionString);

    /// <inheritdoc />
    public Task<IReadOnlyList<string>> AppliedMigrationsAsync(string connectionString, CancellationToken cancellationToken)
        => Migraciones.AppliedMigrationsAsync(connectionString, cancellationToken);

    /// <inheritdoc />
    public Task ApplyMigrationsAsync(string connectionString, CancellationToken cancellationToken)
        => Migraciones.ApplyMigrationsAsync(connectionString, cancellationToken);

    /// <inheritdoc />
    public string DisplayName => "Ventas Online";

    /// <inheritdoc />
    public string Description =>
        "Carrito, pedidos y pago manual. Recojo en tienda: no hay entrega a domicilio.";

    /// <inheritdoc />
    public string Version => "1.0.0";

    // M01=10, M02=20, M04=40. M03 conserva el orden del catálogo modular.
    /// <inheritdoc />
    public int DisplayOrder => 30;

    public IReadOnlyList<ModuleOperation> Operations => [
        new("read", "Consultar pedidos", AdminRole.Editor),
        new("manage", "Preparar, entregar y cancelar pedidos", AdminRole.Editor),
        new("pay", "Registrar pagos manuales", AdminRole.Admin),
        new("configure", "Configurar compra y pago manual", AdminRole.Admin),
    ];

    /// <summary>
    /// Duras: CORE por plataforma, M01 porque no se vende lo que no está
    /// catalogado, y M04 porque comprar exige cuenta —lo que convirtió esa
    /// dependencia en dura el 21 de agosto de 2026—.
    /// </summary>
    public string[] HardDependencies => ["core", "catalog", "crm"];

    /// <summary>
    /// Blandas: M07, que recibe a quien pregunta por un producto «a consultar».
    /// Si no está, la acción no se pinta y <b>nada falla</b>: nunca se lanza una
    /// excepción porque falte una dependencia blanda.
    /// </summary>
    public string[] SoftDependencies => ["b2b"];

    /// <inheritdoc />
    public void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Falta la cadena de conexión '{ConnectionStringName}'.");

        services.TryAddNodeIdentity(configuration);

        // Por el mismo sitio que el instalador: ver PersistenciaDeModulo.
        services.AddDbContext<SalesDbContext>(options => PersistenciaDeModulo.Configurar(
            options, connectionString, SalesDbContext.Schema, SalesDbContext.MigrationsHistoryTable));

        services.AddScoped<OrderCodeAllocator>();
        services.AddScoped<ConfiguracionDeCompra>();
        services.AddScoped<IPlazoDePago>(sp => sp.GetRequiredService<ConfiguracionDeCompra>());
        services.AddScoped<CongeladorDeCliente>();
        services.AddScoped<VencimientoDePlazos>();
        services.AddScoped<CreadorDePedidos>();
        services.AddScoped<CarritoDeCliente>();
        services.AddScoped<GestionDePedidos>();
        services.AddScoped<AvisosDePago>();
        services.AddHostedService<VencimientoEnSegundoPlano>();
        services.AddScoped<IOrderValueAggregateReader, LectorDeValorDePedidos>();
        services.AddScoped<IOrderPaymentAggregateReader, LectorAgregadoDePagos>();

        // La moneda de venta es la que CORE da por acreditada, leída en cada pedido y
        // bajo el bloqueo de moneda, en la transacción del pedido (R10-E13-B). Usa los dos
        // lectores de CORE —IInstallationCurrencyAuthority e
        // IInstallationCurrencyTransactionalAuthority—, que registra CORE y no M03. Por
        // petición: los de CORE lo son.
        services.AddScoped<IAutoridadDeMoneda, AutoridadDeMonedaDeCore>();

        // Lo que CORE pregunta antes de cambiar la moneda: si ya hay pedidos. CORE no
        // implementa este puerto (no lee el schema de otro módulo); lo implementa M03.
        services.AddScoped<IMonetaryRecordsProbe, SondaDeRegistrosMonetarios>();

        // El hueco que M04 declara en su ficha de cliente. Se registra el contrato,
        // no la clase: M04 lo pide al contenedor y comprueba si vino, así que sin M03
        // instalado el hueco se explica y no falla.
        services.AddScoped<ICustomerOrderHistory, HistorialDePedidos>();
        // D1: lectura agregada de la cohorte de pedidos para M10.
        // Se registra solo cuando M03 está activo, sin exponer sales.orders.
        services.AddScoped<IOrderAggregateReader, LectorAgregadoDePedidos>();
    }

    /// <inheritdoc />
    /// <remarks>El cliente consulta lo propio; el personal opera con autoridad local y fotografía de identidad.</remarks>
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPedidosDelClienteEndpoints();
        endpoints.MapCarritoEndpoints();
        endpoints.MapConfiguracionDeCompraEndpoints();
        endpoints.MapGestionDePedidosEndpoints();
    }
}
