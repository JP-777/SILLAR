using Microsoft.Extensions.Configuration;
using Npgsql;
using Sillar.Shared.Replication;

namespace Sillar.Shared.Data;

/// <summary>
/// Cómo llega a una migración de la plataforma el nodo configurado de esta instalación.
/// </summary>
/// <remarks>
/// <para>
/// <b>Por qué hace falta.</b> Las migraciones que rellenan el nodo de cuentas locales (CORE y CRM)
/// sobre cuentas ya existentes tienen que saber en qué nodo viven. Una migración
/// de EF no recibe servicios ni configuración —la crea EF, no el contenedor— y
/// el contrato <c>IModuleMigrations</c> solo pasa una cadena de conexión. Así
/// que el dato viaja <b>en la conexión</b>, como parámetro de sesión de
/// PostgreSQL (<c>-c sillar.node_code=…</c> en <c>Options</c>), y la migración lo
/// lee con <c>current_setting('sillar.node_code', true)</c>.
/// </para>
/// <para>
/// <b>Solo el valor configurado, nunca uno por defecto.</b> Si
/// <c>Sillar:Node:Code</c> no está configurado, la conexión no lleva nada y la
/// migración <b>aborta</b> en cuanto haya una cuenta que rellenar. Un relleno
/// de datos existentes no adivina de dónde son: es la misma razón por la que
/// <see cref="NodeIdentity"/> no pone el nodo como DEFAULT de la base.
/// </para>
/// <para>
/// Lo incorporan el instalador modular
/// (<c>POST /api/setup</c>), el arranque de CORE en desarrollo y las fábricas
/// de diseño de CORE y CRM para <c>dotnet ef</c>. No se modifica IModuleMigrations.
/// </para>
/// </remarks>
public static class NodoConfiguradoParaMigrar
{
    /// <summary>Parámetro de sesión que lee la migración.</summary>
    public const string Parametro = "sillar.node_code";

    /// <summary>La misma clave de configuración, escrita como variable de entorno.</summary>
    public static readonly string VariableDeEntorno = NodeIdentity.SettingKey.Replace(":", "__", StringComparison.Ordinal);

    /// <summary>El nodo configurado, o <c>null</c> si no hay ninguno. Sin valor por defecto.</summary>
    public static string? Configurado(IConfiguration configuration)
        => Limpio(configuration[NodeIdentity.SettingKey]);

    /// <summary>El nodo configurado en el entorno del proceso, o <c>null</c>.</summary>
    /// <remarks>Para la fábrica de diseño, que no tiene <c>IConfiguration</c>.</remarks>
    public static string? DelEntorno()
        => Limpio(Environment.GetEnvironmentVariable(VariableDeEntorno));

    /// <summary>
    /// La cadena con el nodo como parámetro de sesión. Sin nodo, la cadena tal cual.
    /// </summary>
    /// <remarks>
    /// Conserva lo que ya hubiera en <c>Options</c>. El valor se escapa como pide
    /// PostgreSQL para las opciones de arranque: barra invertida y espacio.
    /// </remarks>
    public static string ConNodo(string connectionString, string? nodo)
    {
        if (nodo is null)
        {
            return connectionString;
        }

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var escapado = nodo.Replace(@"\", @"\\", StringComparison.Ordinal).Replace(" ", @"\ ", StringComparison.Ordinal);
        var opcion = $"-c {Parametro}={escapado}";

        builder.Options = string.IsNullOrWhiteSpace(builder.Options) ? opcion : $"{builder.Options} {opcion}";
        return builder.ConnectionString;
    }

    private static string? Limpio(string? valor)
        => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
