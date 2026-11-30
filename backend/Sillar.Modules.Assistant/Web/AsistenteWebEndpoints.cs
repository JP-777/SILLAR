using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Sillar.Core.Contracts;
namespace Sillar.Modules.Assistant.Web;
public static class AsistenteWebEndpoints
{
    public static void MapAsistenteWeb(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/assistant/articles", (AsistenteWeb service, CancellationToken ct) => service.ListarAsync(false, ct));
        routes.MapGet("/api/assistant/articles/{id:guid}", async (Guid id, AsistenteWeb service, CancellationToken ct) =>
            await service.PublicoAsync(id,ct) is { } article ? Results.Ok(article) : Results.NotFound());
        routes.MapPost("/api/assistant/faq", (Pregunta input, AsistenteWeb service, CancellationToken ct) => service.PreguntarAsync(input.Question,ct));
        var admin=routes.MapGroup("/api/admin/assistant/articles").RequireAuthorization(AdminRole.Editor).AddEndpointFilter<CsrfEndpointFilter>();
        admin.MapGet("", (AsistenteWeb service, CancellationToken ct) => service.ListarAsync(true,ct));
        admin.MapPut("/{id:guid}", async(Guid id, ContenidoDeAyuda input, AsistenteWeb service, CancellationToken ct) => { await service.GuardarAsync(id,input,ct); return Results.NoContent(); });
        admin.MapPost("/{id:guid}/publish", async(Guid id, VersionDeAyuda input, AsistenteWeb service, CancellationToken ct) => { await service.PublicarAsync(id,input.ExpectedVersion,false,ct); return Results.NoContent(); });
        admin.MapPost("/{id:guid}/withdraw", async(Guid id, VersionDeAyuda input, AsistenteWeb service, CancellationToken ct) => { await service.PublicarAsync(id,input.ExpectedVersion,true,ct); return Results.NoContent(); });
    }
    public sealed record Pregunta(string? Question);
}
