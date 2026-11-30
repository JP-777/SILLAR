using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;
using Sillar.Shared.Data.Modularity;
using Sillar.Shared.Modularity;

using static Sillar.Api.Tests.HostDePrueba;

namespace Sillar.Api.Tests;

/// <summary>
/// Admisión de M12 WEB y separación de la cuarentena M11. Las observaciones
/// son controladas; las puertas físicas de licencia y activación se prueban en CORE.
/// </summary>
public sealed class AssistantQuarantineTests
{
    private const string AssistantCode = "assistant";
    private const string PaymentsCode = "payments";

    [Fact]
    public void T1_Assistant_esta_en_el_binario_y_en_los_modulos_admitidos()
    {
        var deployment = Path.GetDirectoryName(RutaDelBinario())!;
        Assert.True(File.Exists(Path.Combine(deployment, "Sillar.Modules.Assistant.dll")));

        var discovered = Discover();
        var admitted = Admit(discovered);

        Assert.Contains(discovered, module => module.Code == AssistantCode);
        Assert.DoesNotContain(discovered, module => module.Code == PaymentsCode);
        Assert.Contains(admitted, module => module.Code == AssistantCode);

        Assert.Equal(discovered.Where(module => module.Code != PaymentsCode).Select(module => module.Code),
            admitted.Select(module => module.Code));
    }

    [Fact]
    public void T2_El_plan_incluye_las_migraciones_Assistant_y_excluye_Payments()
    {
        var discovered = Discover();
        var admitted = Admit(discovered);
        var completeGraph = ModuleGraph.Validate(discovered);
        var admittedGraph = ModuleGraph.Validate(admitted);

        Assert.True(completeGraph.IsValid, completeGraph.DescribeErrors());
        Assert.True(admittedGraph.IsValid, admittedGraph.DescribeErrors());

        Assert.Contains(discovered, module => module.Code == AssistantCode);
        Assert.DoesNotContain(discovered, module => module.Code == PaymentsCode);
        Assert.Contains(admitted, module => module.Code == AssistantCode);
        Assert.DoesNotContain(admitted, module => module.Code == PaymentsCode);

        var expectedCodes = completeGraph.InstallationOrder
            .Where(module => module.Code is not PaymentsCode)
            .Select(module => module.Code)
            .ToArray();
        var actualCodes = admittedGraph.InstallationOrder.Select(module => module.Code).ToArray();
        Assert.Equal(expectedCodes, actualCodes);

        var installationPlan = admittedGraph.InstallationOrder
            .Where(module => module is IModuleMigrations)
            .Select(module => module.Code)
            .ToArray();
        Assert.Contains(AssistantCode, installationPlan);

        var assistant = Assert.IsAssignableFrom<IModuleMigrations>(
            Assert.Single(discovered, module => module.Code == AssistantCode));
        var known = assistant.KnownMigrations(
            "Host=127.0.0.1;Database=no_abrir;Username=no_abrir;Password=no_abrir");
        Assert.Contains(known, migration => migration.Contains("AssistantInitial", StringComparison.Ordinal));
        Assert.Contains(known, migration => migration.Contains("AssistantQuotaLedger", StringComparison.Ordinal));
        Assert.Contains(known, migration => migration.Contains("AutoriaEditorialWeb", StringComparison.Ordinal));
    }

    [Fact]
    public async Task T3_Assistant_activo_no_oculta_huellas_de_Payments()
    {
        await ObserveAll(Observation(AssistantCode, hasModule: true, hasActivation: true, isActive: true), Observation(PaymentsCode));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => ObserveAll(
            Observation(AssistantCode, hasModule: true, hasActivation: true, isActive: true),
            Observation(PaymentsCode, hasActivation: true, isActive: true)));
        Assert.Contains("activación activa", error.Message);
        Assert.Contains("No se eliminaron filas", error.Message);
    }

    [Fact]
    public async Task T4_Assistant_historico_no_oculta_medios_de_Payments()
    {
        await ObserveAll(Observation(AssistantCode, hasModule: true, hasActivation: true, hasMedia: true), Observation(PaymentsCode));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => ObserveAll(
            Observation(AssistantCode, hasModule: true, hasActivation: true), Observation(PaymentsCode, hasMedia: true)));
        Assert.Contains("owner_module_code es 'payments'", error.Message);
    }

    [Fact]
    public async Task T5_El_schema_Assistant_es_admitido_pero_Payments_sigue_bloqueado()
    {
        await ObserveAll(Observation(AssistantCode, hasSchema: true), Observation(PaymentsCode));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => ObserveAll(
            Observation(AssistantCode, hasSchema: true), Observation(PaymentsCode, hasSchema: true)));
        Assert.Contains("schema 'payments'", error.Message);
        Assert.Contains("conciliación", error.Message);
        var missing = await Assert.ThrowsAnyAsync<Exception>(() => ObserveAll(Observation(AssistantCode)));
        Assert.Contains("inequívoca", missing.Message);
    }

    [Fact]
    public void T6_El_ajuste_antiguo_no_reintroduce_la_cuarentena_Assistant()
    {
        const string setting = "Modules__AssistantQuarantine";
        var previous = Environment.GetEnvironmentVariable(setting);

        try
        {
            Environment.SetEnvironmentVariable(setting, "true");
            var admitted = Admit(Discover());
            Assert.Contains(admitted, module => module.Code == AssistantCode);
        }
        finally
        {
            Environment.SetEnvironmentVariable(setting, previous);
        }
    }

    [Fact]
    public void T7_Los_demas_modulos_conservan_catalogo_orden_dependencias_y_montaje()
    {
        var discovered = Discover();
        var admitted = Admit(discovered);
        var expected = discovered
            .Where(module => module.Code is not PaymentsCode)
            .ToArray();

        Assert.Contains(discovered, module => module.Code == AssistantCode);
        Assert.DoesNotContain(discovered, module => module.Code == PaymentsCode);
        Assert.Contains(admitted, module => module.Code == AssistantCode);
        Assert.DoesNotContain(admitted, module => module.Code == PaymentsCode);

        Assert.Equal(expected.Select(module => module.Code), admitted.Select(module => module.Code));

        foreach (var pair in expected.Zip(admitted))
        {
            Assert.Equal(pair.First.DisplayName, pair.Second.DisplayName);
            Assert.Equal(pair.First.Version, pair.Second.Version);
            Assert.Equal(pair.First.DisplayOrder, pair.Second.DisplayOrder);
            Assert.Equal(pair.First.HardDependencies, pair.Second.HardDependencies);
            Assert.Equal(pair.First.SoftDependencies, pair.Second.SoftDependencies);
        }

        var backend = BackendDirectory();
        var program = File.ReadAllText(Path.Combine(backend.FullName, "Sillar.Api", "Program.cs"));
        Assert.Contains("foreach (var module in boot.Active)", program);
        Assert.Contains("module.MapEndpoints(app);", program);
    }

    [Fact]
    public void T8_La_guarda_precede_migraciones_y_sincronizacion_y_el_sabotaje_es_rojo()
    {
        var path = Path.Combine(
            BackendDirectory().FullName, "Sillar.Api", "Modularity", "ModuleBootstrapper.cs");
        var source = File.ReadAllText(path);

        Assert.True(GuardPrecedesWrites(source));

        const string guard = "await QuarantinedModules.EnsureSafeAsync(database, cancellationToken);";
        const string sync = "var sync = await synchronizer.SynchronizeAsync(admittedModules, cancellationToken);";
        var sabotaged = source.Replace(guard, string.Empty, StringComparison.Ordinal)
            .Replace(sync, $"{sync}{Environment.NewLine}        {guard}", StringComparison.Ordinal);

        Assert.False(GuardPrecedesWrites(sabotaged));
    }

    [Fact]
    public async Task T9_Una_lectura_fallida_aborta_en_vez_de_suponer_ausencia()
    {
        var observationType = ApiAssembly().GetType(
            "Sillar.Api.Modularity.QuarantinedModuleObservation", throwOnError: true)!;
        var taskType = typeof(Task<>).MakeGenericType(typeof(IReadOnlyList<>).MakeGenericType(observationType));
        var delegateType = typeof(Func<,>).MakeGenericType(typeof(CancellationToken), taskType);
        var token = Expression.Parameter(typeof(CancellationToken), "token");
        var failure = Expression.Throw(
            Expression.New(
                typeof(InvalidOperationException).GetConstructor([typeof(string)])!,
                Expression.Constant("lectura simulada fallida")),
            taskType);
        var reader = Expression.Lambda(delegateType, failure, token).Compile();

        var method = QuarantineType().GetMethods(BindingFlags.Static | BindingFlags.NonPublic)
            .Single(candidate => candidate.Name == "EnsureAllSafeAsync"
                && candidate.GetParameters()[0].ParameterType.IsGenericType);
        var pending = Assert.IsAssignableFrom<Task>(
            method.Invoke(null, [reader, CancellationToken.None]));

        var error = Assert.IsAssignableFrom<Exception>(
            await Record.ExceptionAsync(async () => await pending));
        Assert.Equal("Sillar.Api.Modularity.StartupAbortedException", error.GetType().FullName);
        Assert.Contains("No se pudo acreditar", error.Message);
        Assert.Contains("lectura simulada fallida", error.Message);
    }

    private static bool GuardPrecedesWrites(string source)
    {
        var guard = source.IndexOf(
            "await QuarantinedModules.EnsureSafeAsync(database, cancellationToken);",
            StringComparison.Ordinal);
        var migrations = source.IndexOf(
            "await ApplyMigrationsIfAllowedAsync(builder, database, logger, cancellationToken);",
            StringComparison.Ordinal);
        var synchronization = source.IndexOf(
            "var sync = await synchronizer.SynchronizeAsync(admittedModules, cancellationToken);",
            StringComparison.Ordinal);

        return guard >= 0 && guard < migrations && guard < synchronization;
    }

    private static Task ObserveAll(params object[] observations)
    {
        var type = ApiAssembly().GetType("Sillar.Api.Modularity.QuarantinedModuleObservation", true)!;
        var array = Array.CreateInstance(type, observations.Length);
        for (var index = 0; index < observations.Length; index++) array.SetValue(observations[index], index);
        var listType = typeof(IReadOnlyList<>).MakeGenericType(type);
        var taskType = typeof(Task<>).MakeGenericType(listType);
        var result = typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(listType).Invoke(null, [array]);
        var reader = Expression.Lambda(typeof(Func<,>).MakeGenericType(typeof(CancellationToken), taskType),
            Expression.Constant(result, taskType), Expression.Parameter(typeof(CancellationToken))).Compile();
        return (Task)QuarantineType().GetMethod("EnsureAllSafeAsync", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [reader, CancellationToken.None])!;
    }

    private static object Observation(string code, bool hasModule = false, bool hasActivation = false,
        bool isActive = false, bool hasMedia = false, bool hasSchema = false)
        => Activator.CreateInstance(ApiAssembly().GetType("Sillar.Api.Modularity.QuarantinedModuleObservation", true)!,
            [code, false, true, hasModule, hasActivation, isActive, hasMedia, hasSchema, null])!;

    private static IReadOnlyList<IModule> Discover()
        => QuarantineModuleDiscoveryFixture.Discover();

    private static IReadOnlyList<IModule> Admit(IReadOnlyList<IModule> discovered)
    {
        var method = QuarantineType().GetMethod(
            "Admit", BindingFlags.Static | BindingFlags.NonPublic)!;
        return Assert.IsAssignableFrom<IReadOnlyList<IModule>>(
            method.Invoke(null, [discovered]));
    }

    private static Type QuarantineType() => ApiAssembly().GetType(
        "Sillar.Api.Modularity.QuarantinedModules", throwOnError: true)!;

    private static Assembly ApiAssembly() => Assembly.LoadFrom(RutaDelBinario());

    private static DirectoryInfo BackendDirectory()
    {
        var deployment = new FileInfo(RutaDelBinario()).Directory!;
        return deployment.Parent!.Parent!.Parent!.Parent!;
    }
}
