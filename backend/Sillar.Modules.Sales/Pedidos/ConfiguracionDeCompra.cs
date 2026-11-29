using Microsoft.EntityFrameworkCore;
using Sillar.Core.Contracts;
using Sillar.Modules.Sales.Data;
using Sillar.Modules.Sales.Domain;
using Sillar.Modules.Sales.Dtos;

namespace Sillar.Modules.Sales.Pedidos;

internal interface IPlazoDePago
{
    Task<int> LeerHorasAsync(CancellationToken ct);
}
public sealed record InstruccionesDeCompra(int PaymentDueHours, string? YapePhone, string? YapeHolder, string? PaymentInstructions);
public sealed record ConfiguracionDeCompraDto(Guid Version, int PaymentDueHours, string? YapePhone, string? YapeHolder, string? PaymentInstructions);

/// <summary>Lee la configuración antes de retener una transacción de pedido.</summary>
internal sealed class ConfiguracionDeCompra(SalesDbContext db, IModuleAuthorization authority, TimeProvider clock) : IPlazoDePago
{
    private async Task<CheckoutSettings> Read(CancellationToken ct)
        => await db.Set<CheckoutSettings>().AsNoTracking().SingleAsync(ct);
    public async Task<int> LeerHorasAsync(CancellationToken ct) => (await Read(ct)).PaymentDueHours;
    public async Task<InstruccionesDeCompra> PublicaAsync(CancellationToken ct)
    {
        var s = await Read(ct);
        return new(s.PaymentDueHours, s.YapePhone, s.YapeHolder, s.PaymentInstructions);
    }
    public async Task<ConfiguracionDeCompraDto> ConsultarAsync(CancellationToken ct)
    {
        await authority.RequireAsync("sales", "configure", ct);
        var s = await Read(ct);
        return new(s.Version, s.PaymentDueHours, s.YapePhone, s.YapeHolder, s.PaymentInstructions);
    }
    public async Task<IReadOnlyList<CheckoutSettingsChange>> HistorialAsync(CancellationToken ct)
    {
        await authority.RequireAsync("sales", "configure", ct);
        return await db.Set<CheckoutSettingsChange>().AsNoTracking().OrderByDescending(x => x.Id).Take(50).ToListAsync(ct);
    }
    public async Task<ResultadoDeGestion> GuardarAsync(ConfiguracionDeCompraDto input, CancellationToken ct)
    {
        var actor = await authority.RequireAsync("sales", "configure", ct);
        static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        var phone = Clean(input.YapePhone); var holder = Clean(input.YapeHolder); var instructions = Clean(input.PaymentInstructions);
        if (input.PaymentDueHours is < 1 or > 720)
            return new(false, "El plazo debe estar entre 1 y 720 horas naturales.");
        if ((phone is null) != (holder is null) || (phone is not null && (phone.Length != 9 || phone[0] != '9' || phone.Any(c => c is < '0' or > '9'))))
            return new(false, "Indica juntos el celular peruano de Yape y el nombre de su titular, o deja ambos vacíos.");
        if (holder?.Length > 200 || instructions?.Length > 4000)
            return new(false, "El titular admite 200 caracteres y las instrucciones, 4000.");
        var row = await db.Set<CheckoutSettings>().SingleAsync(ct);
        if (row.Version != input.Version)
            return new(false, "Otra persona cambió la configuración. Recárgala antes de guardar.");
        row.PaymentDueHours = input.PaymentDueHours; row.YapePhone = phone; row.YapeHolder = holder;
        row.PaymentInstructions = instructions; row.Version = Guid.NewGuid();
        db.Set<CheckoutSettingsChange>().Add(new()
        {
            Version = row.Version, PaymentDueHours = row.PaymentDueHours, YapePhone = phone,
            YapeHolder = holder, PaymentInstructions = instructions,
            ActorLocalId = actor.LocalId, ActorName = actor.DisplayName, ActorHomeNode = actor.HomeNode,
            ChangedAt = clock.GetUtcNow()
        });
        // EF confirma configuración y evidencia juntas. No hay evento ni segunda conexión.
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { return new(false, "Otra persona cambió la configuración. Recárgala antes de guardar."); }
        return new(true);
    }
}
