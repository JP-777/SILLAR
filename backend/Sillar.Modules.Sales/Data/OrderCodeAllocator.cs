using Microsoft.EntityFrameworkCore;
using Sillar.Shared.Data.Numbering;

namespace Sillar.Modules.Sales.Data;

/// <summary>Serie anual de esta instalación WEB, dentro de la transacción del pedido.</summary>
/// <remarks>
/// El contrato vigente de JP es año-correlativo. No depende del nombre del nodo ni
/// consulta ajustes bajo el bloqueo monetario. La atribución del nodo sigue en el
/// pedido, separada del código visible. Este contador local no coordina instalaciones
/// independientes; la futura federación ERP queda fuera del alcance de WEB.
/// Un rollback devuelve el número porque no se emplea una secuencia PostgreSQL.
/// </remarks>
internal sealed class OrderCodeAllocator(SalesDbContext database, TimeProvider clock)
{
    internal const string Scope = "instalacion-web";
    private static readonly TransactionalSeriesDefinition Series = new(
        SalesDbContext.Schema, "order_series", "node_code", "year", "last_number");

    public async Task<string> SiguienteAsync(CancellationToken cancellationToken)
    {
        if (database.Database.CurrentTransaction is null)
            throw new InvalidOperationException(
                "El número de pedido exige la misma transacción que persiste el pedido; " +
                "fuera de ella un fallo dejaría un hueco en la serie.");
        var year = OrderCode.AnioDe(clock.GetUtcNow());
        var number = await TransactionalSeriesAllocator.ReserveNextAsync(
            database, Series, Scope, year, cancellationToken);
        return OrderCode.Componer(year, number);
    }
}
