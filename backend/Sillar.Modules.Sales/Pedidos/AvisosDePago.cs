using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Sillar.Core.Contracts;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Sales.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;

namespace Sillar.Modules.Sales.Pedidos;

/// <summary>La identidad, la propiedad, la idempotencia y la escritura atómica se comprueban aquí.</summary>
internal sealed class AvisosDePago(SalesDbContext db, ICurrentCustomerAttribution identity, TimeProvider clock)
{
    private Task<CustomerAttribution?> LeerAutorAsync(CancellationToken ct)
        => db.Database.CurrentTransaction is { } tx
            ? identity.ReadInTransactionAsync(tx.GetDbTransaction(), ct) : identity.ReadAsync(ct);

    private async Task<CustomerAttribution> ExigirAutorAsync(CancellationToken ct)
    {
        var actor = await LeerAutorAsync(ct);
        if (actor is null) throw new ModuleAccessDeniedException(401, "Vuelve a entrar en tu cuenta para informar el pago.");
        if (!actor.EmailVerified) throw new ModuleAccessDeniedException(403, "Verifica tu correo antes de informar el pago.");
        if (actor.AccountLocalId < 1 || string.IsNullOrWhiteSpace(actor.DisplayName) || string.IsNullOrWhiteSpace(actor.HomeNode))
            throw new ModuleAccessDeniedException(503, "No se pudo acreditar la autoría del aviso.");
        return actor;
    }

    public async Task<ResultadoDeAviso> InformarAsync(string code, InformarPago input, CancellationToken ct)
    {
        var actor = await ExigirAutorAsync(ct);
        if (input.RequestId == Guid.Empty || input.Reference?.Length > 200 || input.Reference?.Contains('\0') == true)
            return new(false, 400, "La referencia admite hasta 200 caracteres y el intento debe tener identidad.");
        var reference = string.IsNullOrWhiteSpace(input.Reference) ? null : input.Reference.Trim();
        await using var tx = await TransaccionDeOperacion.AbrirSiHaceFaltaAsync(db, IsolationLevel.ReadCommitted, null, ct);
        // El pedido ajeno no se bloquea ni se distingue del inexistente.
        var row = await db.Orders.FromSqlInterpolated($"SELECT * FROM sales.orders WHERE order_code = {code} AND customer_id = {actor.CustomerId} AND is_active FOR UPDATE")
            .AsNoTracking().SingleOrDefaultAsync(ct);
        if (row is null) return new(false, 404, "El pedido no existe.");
        var p = BloqueoDePedido.RastrearActual(db, row);
        actor = await ExigirAutorAsync(ct);
        if (actor.CustomerId != p.CustomerId) return new(false, 404, "El pedido no existe.");
        var previous = await db.OrderPaymentNotices.AsNoTracking()
            .SingleOrDefaultAsync(x => x.OrderId == p.OrderId && x.RequestId == input.RequestId, ct);
        if (previous is not null) return previous.Reference == reference
            ? new(true, Replayed: true)
            : new(false, 409, "Ese intento ya contiene otra referencia. Consulta los avisos antes de iniciar uno nuevo.");
        if (p.Status is not (OrderStatus.PendingPayment or OrderStatus.PaymentToVerify or OrderStatus.Expired))
            return new(false, 409, "Este pedido ya pasó a atención o está cerrado. Consulta su estado o contacta con la tienda.");
        if (await db.OrderPaymentNotices.CountAsync(x => x.OrderId == p.OrderId, ct) >= 20)
            return new(false, 409, "Este pedido ya tiene 20 avisos. Contacta con la tienda para aclarar el pago.");
        var now = clock.GetUtcNow();
        var notice = new OrderPaymentNotice { OrderId = p.OrderId, RequestId = input.RequestId, Reference = reference,
            ReportedAt = now, WasLate = now >= p.PaymentDueAt, ReportedByName = actor.DisplayName,
            ReportedByCustomerAccountLocalId = actor.AccountLocalId, ReportedByCustomerAccountHomeNode = actor.HomeNode };
        db.OrderPaymentNotices.Add(notice);
        if (p.Status == OrderStatus.PendingPayment)
        {
            var next = notice.WasLate ? OrderStatus.Expired : OrderStatus.PaymentToVerify;
            db.OrderStatusChanges.Add(new OrderStatusChange { OrderId = p.OrderId, FromStatus = p.Status, ToStatus = next,
                ChangedAt = now, PaymentNoticeId = notice.OrderPaymentNoticeId });
            p.Status = next;
        }
        // Un aviso nunca acredita dinero. La transición del sistema conserva los tres campos de personal nulos.
        await db.SaveChangesAsync(ct);
        await tx.CompletarAsync(ct);
        return new(true);
    }

    internal static Task<List<AvisoDePago>> LeerAsync(SalesDbContext data, Guid orderId, CancellationToken ct)
        => data.OrderPaymentNotices.AsNoTracking().Where(x => x.OrderId == orderId)
            .OrderBy(x => x.ReportedAt).ThenBy(x => x.OrderPaymentNoticeId)
            .Select(x => new AvisoDePago(x.Reference, x.ReportedAt, x.WasLate, x.ReportedByName)).ToListAsync(ct);
}
