using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Sillar.Core.Contracts;
using Sillar.Modules.Assistant.Data;
using Sillar.Modules.Assistant.Data.Entities;
using Sillar.Modules.Assistant.Data.Repositories;
using Sillar.Modules.Assistant.Services;
using Sillar.Shared.Replication;

namespace Sillar.Modules.Assistant.Web;

/// <summary>Identidad persistida que el host leyó de CORE durante el arranque.</summary>
public sealed record InstalacionDelAsistente(Guid Id);
public sealed record ContenidoDeAyuda(string Question, string Answer, long ExpectedVersion);
public sealed record VersionDeAyuda(long ExpectedVersion);
public sealed record ArticuloDeAyuda(Guid Id, long Version, string Question, string Answer, bool Published, bool HasDraft);

/// <summary>FAQ local y edición de respuestas. Ningún proveedor externo genera contenido.</summary>
public sealed class AsistenteWeb(AssistantDbContext db, InstalacionDelAsistente installation,
    IModuleAuthorization authority, NodeIdentity node, TimeProvider clock)
{
    private async Task<AuthorizedAdmin> Autorizar(string operation, CancellationToken ct)
        => db.Database.CurrentTransaction is { } tx
            ? await authority.RequireInTransactionAsync("assistant", operation, tx.GetDbTransaction(), ct)
            : await authority.RequireAsync("assistant", operation, ct);

    public async Task<IReadOnlyList<ArticuloDeAyuda>> ListarAsync(bool admin, CancellationToken ct)
    {
        if (admin) await Autorizar("read", ct);
        var articles = await db.Articles.AsNoTracking().Where(a => a.InstallationId == installation.Id)
            .OrderByDescending(a => a.CreatedAt).Take(200).ToListAsync(ct);
        var ids = articles.Select(a => admin ? a.CurrentDraftRevisionId ?? a.CurrentPublishedRevisionId : a.CurrentPublishedRevisionId)
            .Where(id => id != null).ToArray();
        var revisions = await db.Revisions.AsNoTracking().Where(r => r.InstallationId == installation.Id && ids.Contains(r.Id)).ToDictionaryAsync(r => r.Id, ct);
        return articles.Select(a => {
            var id = admin ? a.CurrentDraftRevisionId ?? a.CurrentPublishedRevisionId : a.CurrentPublishedRevisionId;
            if (id is null || !revisions.TryGetValue(id.Value, out var r) || r.ArticleId != a.Id) return null;
            if (!admin && !EditorialPersistencePolicy.IsCurrentPublishedRevision(a, r)) return null;
            return new ArticuloDeAyuda(a.Id, a.Version, r.Question, r.Answer, a.CurrentPublishedRevisionId != null, a.CurrentDraftRevisionId != null);
        }).OfType<ArticuloDeAyuda>().ToArray();
    }

    public async Task<ArticuloDeAyuda?> PublicoAsync(Guid id, CancellationToken ct)
        => (await ListarAsync(false, ct)).SingleOrDefault(a => a.Id == id);

    public async Task<object> PreguntarAsync(string? question, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(question) || question.Length > 500)
            throw new ModuleAccessDeniedException(400, "Escribe una consulta de hasta 500 caracteres.");
        var rows = await ListarAsync(false, ct);
        var key = FaqService.Normalize(question);
        var exact = rows.Where(x => FaqService.Normalize(x.Question) == key).ToArray();
        if (exact.Length == 1) return new { status = "respuesta", answer = exact[0].Answer, article = exact[0], suggestions = Array.Empty<ArticuloDeAyuda>() };
        var words = key.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2).ToArray();
        var suggestions = rows.Select(x => new { article = x, score = words.Count(w => FaqService.Normalize(x.Question).Contains(w, StringComparison.Ordinal)) })
            .Where(x => x.score > 0).OrderByDescending(x => x.score).Take(5).Select(x => x.article).ToArray();
        return new { status = "sin_respuesta", answer = "No tengo una respuesta publicada para esa consulta. Puedes revisar las preguntas relacionadas o contactar con la tienda.", article = (ArticuloDeAyuda?)null, suggestions };
    }

    public async Task GuardarAsync(Guid id, ContenidoDeAyuda input, CancellationToken ct)
    {
        await Autorizar("edit", ct);
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(input.Question) || input.Question.Length > 500
            || string.IsNullOrWhiteSpace(input.Answer) || input.Answer.Length > 10000 || input.ExpectedVersion < 0)
            throw new ModuleAccessDeniedException(400, "Completa la pregunta (hasta 500 caracteres) y su respuesta (hasta 10 000).");
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        var article = await BloquearAsync(id, ct);
        var actor = await Autorizar("edit", ct);
        if (article is null) {
            if (input.ExpectedVersion != 0) throw new ModuleAccessDeniedException(404, "La pregunta ya no existe.");
            article = new EditorialArticleRow { Id=id, InstallationId=installation.Id, WriterNode=node.Code, CreatedAt=clock.GetUtcNow() };
            db.Articles.Add(article);
        }
        ComprobarVersion(article, input.ExpectedVersion);
        var revision = new EditorialRevisionRow { Id=Guid.CreateVersion7(), ArticleId=id, InstallationId=installation.Id,
            Question=input.Question.Trim(), QuestionKey=FaqService.Normalize(input.Question), Answer=input.Answer.Trim(),
            Title=input.Question.Trim()[..Math.Min(input.Question.Trim().Length,200)], PublicUrl=$"/ayuda/{id}", CreatedAt=clock.GetUtcNow() };
        db.Revisions.Add(revision); article.CurrentDraftRevisionId=revision.Id; article.Version++;
        await db.SaveChangesAsync(ct); await AnotarAsync(article, "borrador", actor, ct); await tx.CommitAsync(ct);
    }

    public async Task PublicarAsync(Guid id, long expectedVersion, bool withdraw, CancellationToken ct)
    {
        await Autorizar("publish", ct);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        var article = await BloquearAsync(id, ct) ?? throw new ModuleAccessDeniedException(404,"La pregunta no existe.");
        var actor = await Autorizar("publish", ct); ComprobarVersion(article, expectedVersion);
        if (withdraw) {
            // Retirar no borra la respuesta ni altera su revisión publicada anterior.
            if (article.CurrentDraftRevisionId is null && article.CurrentPublishedRevisionId is { } publishedId) {
                var old = await db.Revisions.SingleAsync(r => r.Id==publishedId && r.ArticleId==id && r.InstallationId==installation.Id,ct);
                var draft = new EditorialRevisionRow { Id=Guid.CreateVersion7(), ArticleId=id, InstallationId=installation.Id,
                    Question=old.Question, QuestionKey=old.QuestionKey, Answer=old.Answer, Title=old.Title, PublicUrl=old.PublicUrl, CreatedAt=clock.GetUtcNow() };
                db.Revisions.Add(draft); article.CurrentDraftRevisionId=draft.Id;
            }
            article.CurrentPublishedRevisionId=null;
        }
        else {
            var revision = await db.Revisions.SingleOrDefaultAsync(r => r.Id==article.CurrentDraftRevisionId && r.ArticleId==id && r.InstallationId==installation.Id, ct)
                ?? throw new ModuleAccessDeniedException(409,"Guarda un borrador antes de publicarlo.");
            revision.PublishedAt=clock.GetUtcNow(); revision.PublishedArticleVersion=article.Version+1;
            article.CurrentPublishedRevisionId=revision.Id; article.CurrentDraftRevisionId=null;
        }
        article.Version++; await db.SaveChangesAsync(ct);
        await AnotarAsync(article, withdraw ? "retirada" : "publicación", actor, ct); await tx.CommitAsync(ct);
    }
    private Task<EditorialArticleRow?> BloquearAsync(Guid id, CancellationToken ct)
        => db.Articles.FromSqlInterpolated($"SELECT * FROM assistant.knowledge_articles WHERE id={id} AND installation_id={installation.Id} FOR UPDATE").SingleOrDefaultAsync(ct);
    private static void ComprobarVersion(EditorialArticleRow article, long expected) {
        if(article.Version!=expected) throw new ModuleAccessDeniedException(409,"Otra persona modificó esta pregunta. Actualiza antes de guardar.");
    }
    private Task AnotarAsync(EditorialArticleRow article, string action, AuthorizedAdmin actor, CancellationToken ct)
        => db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO assistant.editorial_changes(id, article_id, version, action, author_name, author_local_id, author_home_node, happened_at) VALUES ({Guid.CreateVersion7()}, {article.Id}, {article.Version}, {action}, {actor.DisplayName}, {actor.LocalId}, {actor.HomeNode}, {clock.GetUtcNow()})", ct);
}
