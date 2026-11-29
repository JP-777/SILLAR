using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Sillar.Core.Contracts;
using Sillar.Modules.Sales.Pedidos;

namespace Sillar.Modules.Sales.Endpoints;

internal static class ConfiguracionDeCompraEndpoints
{
    public static void MapConfiguracionDeCompraEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/sales/checkout-information", async (ConfiguracionDeCompra service, CancellationToken ct)
            => Results.Ok(await service.PublicaAsync(ct))).AllowAnonymous();
        var admin = endpoints.MapGroup("/api/admin/sales/checkout-settings")
            .RequireAuthorization(AdminRole.Admin).AddEndpointFilter<CsrfEndpointFilter>();
        admin.MapGet("", async (ConfiguracionDeCompra service, CancellationToken ct) => Results.Ok(await service.ConsultarAsync(ct)));
        admin.MapGet("/history", async (ConfiguracionDeCompra service, CancellationToken ct) => Results.Ok(await service.HistorialAsync(ct)));
        admin.MapPut("", async (ConfiguracionDeCompraDto input, ConfiguracionDeCompra service, CancellationToken ct) =>
        {
            var result = await service.GuardarAsync(input, ct);
            return result.Success ? Results.NoContent() : Results.Problem(statusCode: 409, title: "No se guardó la configuración", detail: result.Error);
        });
    }
}
