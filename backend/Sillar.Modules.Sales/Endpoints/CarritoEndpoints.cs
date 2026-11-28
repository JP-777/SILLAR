using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Sillar.Modules.Crm.Contracts;
using Sillar.Modules.Sales.Dtos;
using Sillar.Modules.Sales.Pedidos;

namespace Sillar.Modules.Sales.Endpoints;

internal static class CarritoEndpoints
{
    public static void MapCarritoEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/sales/cart").WithTags("Carrito del cliente")
            .RequireAuthorization(CustomerAuthorization.PolicyName).AddEndpointFilter<CustomerCsrfEndpointFilter>();
        group.MapGet("", async (CarritoDeCliente cart, CancellationToken ct) => Results.Ok(await cart.LeerAsync(ct)));
        group.MapPut("/selection", async (SeleccionDeCarrito request, CarritoDeCliente cart, CancellationToken ct) =>
            Result(await cart.ElegirAsync(request, ct)));
        group.MapPut("/lines/{lineKey:int}", async (int lineKey, CantidadDeCarrito request, CarritoDeCliente cart, CancellationToken ct) =>
            Result(await cart.CambiarCantidadAsync(lineKey, request.Quantity, ct)));
        group.MapPost("/confirm", async (ConfirmarCarrito request, CarritoDeCliente cart, CancellationToken ct) =>
        {
            var result = await cart.ConfirmarAsync(request.AttemptKey, request.ReviewToken, ct);
            return result.Creado ? Results.Ok(result) : PedidosDelClienteEndpoints.RespuestaDeRechazo(result.Motivo);
        });
    }
    private static IResult Result(ResultadoDeGestion result) => result.Success ? Results.NoContent()
        : Results.Problem(title: "Revisa tu carrito", detail: result.Error, statusCode: 409);
}
