namespace Sillar.Modules.Sales.Domain;

/// <summary>Contador local anual de la instalación WEB; conserva los ámbitos históricos.</summary>
/// <remarks>
/// No se replica y ninguna tabla replicada lo referencia: el pedido conserva el código
/// como texto. El ámbito vigente es instalacion-web, independiente del nombre del nodo.
/// Se mantiene la columna histórica node_code para no destruir contadores anteriores.
/// El incremento es transaccional: rollback devuelve el número. Reinicia cada año de Lima.
/// </remarks>
public class OrderSeries
{
    /// <summary>Identidad de la fila. Local del nodo, nunca se muestra.</summary>
    public int OrderSeriesId { get; set; }

    /// <summary>Ámbito local de la serie; columna histórica node_code.</summary>
    public required string NodeCode { get; set; }

    /// <summary>El año de la serie.</summary>
    public int Year { get; set; }

    /// <summary>
    /// El último número entregado. Empieza en cero: el primer pedido recibe el 1.
    /// </summary>
    public int LastNumber { get; set; }

    /// <summary>Cuándo se creó la serie.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Cuándo entregó su último número. La escribe el trigger.</summary>
    public DateTimeOffset UpdatedAt { get; set; }
}
