using System.Data.Common;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Sillar.Core.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Dtos;
using Sillar.Modules.Sales.Pedidos;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Sales.Tests;

/// <summary>R-1: ningún ajuste pide otra conexión mientras el pedido retiene el bloqueo monetario.</summary>
/// <remarks>Adapta la antigua captura de etiqueta al plazo vigente. Base guionada; no acredita PostgreSQL.</remarks>
public sealed class PlazoCapturadoAntesDelBloqueoTests
{
    private const string Bloqueo = "pg_advisory_xact_lock_shared(";
    private const string Serie = "\"sales\".\"order_series\"";
    private const string CargaDeAjustes = "AJUSTES: RECARGA CON OTRA CONEXIÓN";
    private const string MonedaPrevia = "MONEDA: LECTURA PREVIA";
    private const string MonedaEnTransaccion = "MONEDA: LECTURA EN LA TRANSACCIÓN";
    private static readonly string LecturaDePlazo = "AJUSTE: " + SalesSettingsKeys.PaymentDueHours;
    private static readonly DateTimeOffset Ahora = new(2026, 11, 6, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid Item = Guid.CreateVersion7();

    [Fact]
    public async Task El_plazo_se_lee_una_vez_antes_de_abrir_transaccion_y_bloqueo()
    {
        var ajustes = new AjustesObservados(48); var m = Montar(ajustes);
        await CrearHastaElGuardado(m);
        var pasos = m.Base.Pasos;
        Assert.True(pasos.IndexOf(LecturaDePlazo) < pasos.IndexOf("BEGIN"));
        Assert.True(pasos.IndexOf("BEGIN") < pasos.FindIndex(p => p.Contains(Bloqueo, StringComparison.Ordinal)));
        Assert.Equal([SalesSettingsKeys.PaymentDueHours], ajustes.Lecturas.Select(l => l.Clave));
        Assert.DoesNotContain(ajustes.Lecturas, l => l.EnTransaccion || l.BajoBloqueo);
    }

    [Fact]
    public async Task Cambio_posterior_no_reescribe_el_plazo_capturado_y_el_siguiente_si_lo_lee()
    {
        var ajustes = new AjustesObservados(48);
        var primero = Montar(ajustes, alEjecutar: sql =>
        {
            if (sql.Contains(Bloqueo, StringComparison.Ordinal)) { ajustes.Horas = 72; ajustes.Invalidar(); }
        });
        await CrearHastaElGuardado(primero);
        Assert.Equal(0, ajustes.Cargas); Assert.Equal(0, ajustes.CargasBajoBloqueo);
        Assert.Contains(Ahora.AddHours(48), primero.Base.Comandos.Single(c => EsInsercionDelPedido(c.Texto)).Valores.Values.OfType<DateTimeOffset>());
        Assert.Equal("2026-0007", CodigoInsertado(primero.Base));
        var siguiente = Montar(ajustes); await CrearHastaElGuardado(siguiente);
        Assert.Contains(Ahora.AddHours(72), siguiente.Base.Comandos.Single(c => EsInsercionDelPedido(c.Texto)).Valores.Values.OfType<DateTimeOffset>());
        Assert.Equal(1, ajustes.Cargas); Assert.Equal(0, ajustes.CargasBajoBloqueo);
    }

    [Fact]
    public async Task Recarga_invalidada_termina_antes_del_begin_y_no_pide_conexion_bajo_bloqueo()
    {
        var ajustes = new AjustesObservados(48); ajustes.Invalidar(); var m = Montar(ajustes);
        await CrearHastaElGuardado(m);
        Assert.Equal(1, ajustes.Cargas); Assert.Equal(0, ajustes.CargasBajoBloqueo);
        var pasos = m.Base.Pasos;
        Assert.True(pasos.IndexOf(CargaDeAjustes) < pasos.IndexOf("BEGIN"));
        var bloqueo = pasos.FindIndex(p => p.Contains(Bloqueo, StringComparison.Ordinal));
        Assert.DoesNotContain(CargaDeAjustes, pasos.Skip(bloqueo));
        Assert.DoesNotContain(MonedaPrevia, pasos.Skip(bloqueo));
        var tx = Assert.Single(m.Base.Transacciones); var (vista, conexion) = Assert.Single(m.Moneda.EnTransaccion);
        Assert.Same(tx, vista); Assert.Same(m.Base.Conexion, conexion);
    }

    [Fact]
    public async Task Se_conserva_el_orden_moneda_plazo_begin_bloqueo_moneda_numero_guardado()
    {
        var m = Montar(new AjustesObservados(48)); await CrearHastaElGuardado(m);
        var p = m.Base.Pasos;
        var indices = new[] { p.IndexOf(MonedaPrevia), p.IndexOf(LecturaDePlazo), p.IndexOf("BEGIN"),
            p.FindIndex(x => x.Contains(Bloqueo, StringComparison.Ordinal)), p.IndexOf(MonedaEnTransaccion),
            p.FindIndex(x => x.Contains(Serie, StringComparison.Ordinal)), p.FindIndex(EsInsercionDelPedido), p.LastIndexOf("ROLLBACK") };
        Assert.All(indices, i => Assert.True(i >= 0)); Assert.Equal(indices.Order(), indices);
    }

    [Theory]
    [InlineData(1)] [InlineData(48)] [InlineData(720)]
    public async Task El_plazo_configurado_se_congela_sin_depender_de_etiqueta(int horas)
    {
        var m = Montar(new AjustesObservados(horas)); await CrearHastaElGuardado(m);
        Assert.Equal("2026-0007", CodigoInsertado(m.Base));
        Assert.Contains(Ahora.AddHours(horas), m.Base.Comandos.Single(c => EsInsercionDelPedido(c.Texto)).Valores.Values.OfType<DateTimeOffset>());
    }

    [Fact]
    public async Task Fallo_al_guardar_deshace_tambien_el_numero()
    {
        var m = Montar(new AjustesObservados(48)); await CrearHastaElGuardado(m);
        Assert.Equal("ROLLBACK", m.Base.Pasos[^1]); Assert.DoesNotContain("COMMIT", m.Base.Pasos);
        Assert.Single(m.Base.Transacciones);
        Assert.True(m.Base.Pasos.FindIndex(x => x.Contains(Serie, StringComparison.Ordinal)) < m.Base.Pasos.FindIndex(EsInsercionDelPedido));
    }

    [Fact]
    public async Task Sin_moneda_acreditada_no_se_lee_configuracion_ni_se_abre_transaccion()
    {
        var ajustes = new AjustesObservados(48); var m = Montar(ajustes, moneda: null);
        Assert.Equal(MotivoDeNoCreacion.MonedaSinAutoridad, (await Crear(m)).Motivo);
        Assert.Empty(ajustes.Lecturas); Assert.Empty(m.Moneda.EnTransaccion); Assert.DoesNotContain("BEGIN", m.Base.Pasos);
    }

    [Fact]
    public void El_numerador_no_recibe_ni_busca_configuracion_ni_identidad_del_nodo()
    {
        Assert.Equal([typeof(SalesDbContext), typeof(TimeProvider)], typeof(OrderCodeAllocator).GetConstructors().Single().GetParameters().Select(p => p.ParameterType));
        Assert.Equal([typeof(CancellationToken)], typeof(OrderCodeAllocator).GetMethod(nameof(OrderCodeAllocator.SiguienteAsync))!.GetParameters().Select(p => p.ParameterType));
        var codigo = SoloCodigo("Sillar.Modules.Sales/Data/OrderCodeAllocator.cs");
        foreach (var prohibido in new[] { "ISettingsReader", "IPlazoDePago", "SettingsCache", "SiteSetting", "CoreDbContext", "IServiceScopeFactory", "IServiceProvider", "CreateScope", "GetRequiredService", ".Get(", ".Get<" })
            Assert.DoesNotContain(prohibido, codigo, StringComparison.Ordinal);
    }

    [Fact]
    public void Toda_lectura_de_ajustes_del_creador_va_antes_de_abrir_transaccion()
    {
        var codigo = SoloCodigo("Sillar.Modules.Sales/Pedidos/CreadorDePedidos.cs");
        var begin = codigo.IndexOf("TransaccionDeOperacion.AbrirSiHaceFaltaAsync", StringComparison.Ordinal);
        var lecturas = Regex.Matches(codigo, @"\bajustes\.").Select(x => x.Index).ToList();
        Assert.True(begin > 0); Assert.Single(lecturas); Assert.All(lecturas, i => Assert.True(i < begin));
        Assert.Contains("numerador.SiguienteAsync(cancellationToken)", codigo, StringComparison.Ordinal);
    }

    // ============================================================ montaje

    private sealed record Montaje(BaseGuionadaDeVentas Base, CreadorDePedidos Creador, MonedaAnotada Moneda);

    private static Montaje Montar(AjustesObservados ajustes, string? moneda = "PEN", Action<string>? alEjecutar = null)
    {
        var base_ = new BaseGuionadaDeVentas
        {
            Responde = sql => sql.Contains("current_setting('lock_timeout')", StringComparison.Ordinal)
                ? BaseGuionadaDeVentas.Escalar("Value", "0")
                : null,
            RespondeEscalar = sql => sql.Contains(Serie, StringComparison.Ordinal) ? 7 : null,
            FallaAlEjecutar = sql =>
            {
                alEjecutar?.Invoke(sql);
                return EsInsercionDelPedido(sql) ? new GuardadoDetenido() : null;
            },
        };
        ajustes.Base = base_;
        var contexto = base_.Contexto();
        var monedas = new MonedaAnotada(base_, moneda);

        var creador = new CreadorDePedidos(
            contexto,
            new CongeladorDeCliente(new Dobles.M04Dice(Dobles.Cliente(Guid.CreateVersion7()))),
            new Dobles.CatalogoDice().Con(Item, activo: true, precio: 8.50m),
            new OrderCodeAllocator(contexto, new Dobles.RelojFijo(Ahora)),
            ajustes,
            monedas,
            new Dobles.RelojFijo(Ahora),
            NullLogger<CreadorDePedidos>.Instance);

        return new Montaje(base_, creador, monedas);
    }

    private static Task<ResultadoDeCreacion> Crear(Montaje m)
        => m.Creador.CrearAsync(Guid.CreateVersion7(), [new LineaPedida(Item, 1)], TestContext.Current.CancellationToken);

    /// <summary>
    /// Recorre el pedido entero hasta la inserción, que la base guionada detiene: sin
    /// servidor, EF no puede leer lo que devolvería el <c>INSERT</c>. Lo que se mira es
    /// todo lo anterior al <c>COMMIT</c>.
    /// </summary>
    private static async Task CrearHastaElGuardado(Montaje m)
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => Crear(m));
        Assert.IsType<GuardadoDetenido>(error.InnerException);
    }

    private static bool EsInsercionDelPedido(string sql)
        => Regex.IsMatch(sql, @"INSERT INTO ""?sales""?\.""?orders""?\s*\(");

    private static string CodigoInsertado(BaseGuionadaDeVentas base_)
    {
        var insercion = Assert.Single(base_.Comandos, c => EsInsercionDelPedido(c.Texto));
        return Assert.Single(
            insercion.Valores.Values.OfType<string>(),
            v => Regex.IsMatch(v, @"^\d{4}-\d{4,}$"));
    }

    /// <summary>Si el bloqueo compartido está tomado y su transacción no ha terminado.</summary>
    private static bool BloqueoRetenido(BaseGuionadaDeVentas? base_)
    {
        if (base_ is null)
        {
            return false;
        }

        var bloqueo = base_.Pasos.FindLastIndex(p => p.Contains(Bloqueo, StringComparison.Ordinal));
        var fin = base_.Pasos.FindLastIndex(p => p is "COMMIT" or "ROLLBACK");
        return bloqueo >= 0 && fin < bloqueo;
    }

    private static bool TransaccionAbierta(BaseGuionadaDeVentas? base_)
    {
        if (base_ is null)
        {
            return false;
        }

        var begin = base_.Pasos.LastIndexOf("BEGIN");
        var fin = base_.Pasos.FindLastIndex(p => p is "COMMIT" or "ROLLBACK");
        return begin >= 0 && fin < begin;
    }

    /// <summary>Lo que lanza la base guionada al insertar el pedido.</summary>
    private sealed class GuardadoDetenido() : Exception("La base guionada no inserta pedidos.");

    /// <summary>
    /// La caché de configuración, observada. Como la real, una lectura con la caché
    /// invalidada recarga; aquí, además, la recarga queda anotada con el momento en que
    /// ocurrió, porque es la que pediría otra conexión del pool.
    /// </summary>
    private sealed class AjustesObservados(int horas) : IPlazoDePago
    {
        private bool invalidada;

        public int Horas { get; set; } = horas;

        public BaseGuionadaDeVentas? Base { get; set; }

        public List<(string Clave, bool EnTransaccion, bool BajoBloqueo)> Lecturas { get; } = [];

        public int Cargas { get; private set; }

        public int CargasBajoBloqueo { get; private set; }

        public void Invalidar() => invalidada = true;

        public Task<int> LeerHorasAsync(CancellationToken ct)
        {
            Anotar(SalesSettingsKeys.PaymentDueHours);
            return Task.FromResult(Horas);
        }

        private void Anotar(string clave)
        {
            var bajoBloqueo = BloqueoRetenido(Base);

            if (invalidada)
            {
                invalidada = false;
                Cargas++;
                if (bajoBloqueo)
                {
                    CargasBajoBloqueo++;
                }

                Base?.Pasos.Add(CargaDeAjustes);
            }

            Lecturas.Add((clave, TransaccionAbierta(Base), bajoBloqueo));
            Base?.Pasos.Add("AJUSTE: " + clave);
        }
    }

    /// <summary>La autoridad de moneda, que anota cada lectura y la conexión con que llegó.</summary>
    private sealed class MonedaAnotada(BaseGuionadaDeVentas base_, string? codigo) : IAutoridadDeMoneda
    {
        public List<(DbTransaction Transaccion, DbConnection? Conexion)> EnTransaccion { get; } = [];

        public Task<LecturaDeMonedaDeVenta> MonedaDeVentaAsync(CancellationToken cancellationToken)
        {
            base_.Pasos.Add(MonedaPrevia);
            return Task.FromResult(Lectura());
        }

        public Task<LecturaDeMonedaDeVenta> LeerEnTransaccionAsync(DbTransaction transaccion, CancellationToken cancellationToken)
        {
            base_.Pasos.Add(MonedaEnTransaccion);
            EnTransaccion.Add((transaccion, transaccion.Connection));
            return Task.FromResult(Lectura());
        }

        private LecturaDeMonedaDeVenta Lectura()
            => codigo is null ? LecturaDeMonedaDeVenta.SinAutoridad : LecturaDeMonedaDeVenta.Acreditada(codigo);
    }

    // ============================================================ fuentes

    private static string SoloCodigo(string relativa)
    {
        var ruta = Path.Combine(Backend(), relativa.Replace('/', Path.DirectorySeparatorChar));
        return string.Join('\n', File.ReadAllLines(ruta)
            .Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));
    }

    private static string Backend()
    {
        for (var directorio = new DirectoryInfo(AppContext.BaseDirectory); directorio is not null; directorio = directorio.Parent)
        {
            if (File.Exists(Path.Combine(directorio.FullName, "backend", "Sillar.sln")))
            {
                return Path.Combine(directorio.FullName, "backend");
            }
        }

        throw new DirectoryNotFoundException("No se encontró la raíz del repositorio.");
    }
}
