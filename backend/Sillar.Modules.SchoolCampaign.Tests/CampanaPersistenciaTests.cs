using System.Data.Common;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Core.Contracts;
using Sillar.Modules.Catalog.Contracts;
using Sillar.Modules.Catalog.Data;
using Sillar.Modules.Catalog.Domain;

namespace Sillar.Modules.SchoolCampaign.Tests;

public sealed class CampanaPersistenciaTests(SchoolDbFixture fixture) : IClassFixture<SchoolDbFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;
    private static SeasonInput Temporada(long version = 0, decimal descuento = 10) => new("Campaña de prueba", "Lista escolar",
        new DateOnly(2026, 1, 1), new DateOnly(2030, 12, 31), descuento, true, version);
    private static string Clave() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private SchoolService Servicio(SchoolDbContext db, IServiceScope scope, Autoridad? auth = null, Moneda? moneda = null) =>
        new(db, auth ?? new(), scope.ServiceProvider.GetRequiredService<ICatalogService>(), moneda ?? new(), TimeProvider.System);
    private async Task<ModuleAccessDeniedException> Rechaza(int status, Func<Task> action)
    {
        var error = await Assert.ThrowsAsync<ModuleAccessDeniedException>(action);
        Assert.Equal(status, error.StatusCode);
        return error;
    }
    private async Task<(Guid Id, string Key)> Solicitud()
    {
        await using var db = fixture.Open();
        using var scope = fixture.Services.CreateScope();
        var service = Servicio(db, scope);
        var season = Guid.NewGuid();
        await service.SaveSeasonAsync(season, Temporada(), Ct);
        var key = Clave();
        await service.SubmitAsync(new(Guid.NewGuid(), season, key, "Persona de prueba", "999111222", "", "", "Cuaderno"), Ct);
        return ((await service.PublicAsync(key, Ct)).Id, key);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100.01)]
    [InlineData(1.001)]
    public async Task Descuento_invalido_no_escribe_ni_campana_ni_historial(decimal descuento)
    {
        await using var db = fixture.Open(); using var scope = fixture.Services.CreateScope();
        var id = Guid.NewGuid();
        await Rechaza(400, () => Servicio(db, scope).SaveSeasonAsync(id, Temporada(descuento: descuento), Ct));
        Assert.False(await db.Seasons.AnyAsync(x => x.Id == id, Ct));
        Assert.False(await db.SeasonChanges.AnyAsync(x => x.SeasonId == id, Ct));
    }

    [Fact]
    public async Task Descuento_guarda_antes_despues_y_autor_congelado_y_rechaza_version_obsoleta()
    {
        var id = Guid.NewGuid(); var auth = new Autoridad();
        using var scope = fixture.Services.CreateScope();
        await using (var db = fixture.Open()) await Servicio(db, scope, auth).SaveSeasonAsync(id, Temporada(), Ct);
        auth.Persona = new(8, "Otra persona", "otro-nodo", "otra@sillar.test", AdminRole.Admin);
        await using (var db = fixture.Open()) await Servicio(db, scope, auth).SaveSeasonAsync(id, Temporada(1, 30), Ct);
        await using (var db = fixture.Open()) await Rechaza(409, () => Servicio(db, scope).SaveSeasonAsync(id, Temporada(1, 50), Ct));
        await using var lectura = fixture.Open();
        var cambios = await lectura.SeasonChanges.Where(x => x.SeasonId == id).OrderBy(x => x.Version).ToListAsync(Ct);
        Assert.Equal(2, cambios.Count);
        Assert.Null(cambios[0].BeforeJson);
        Assert.Equal((7, "Persona original", "nodo-original"), (cambios[0].AuthorLocalId, cambios[0].AuthorName, cambios[0].AuthorHomeNode));
        Assert.Equal((8, "Otra persona", "otro-nodo"), (cambios[1].AuthorLocalId, cambios[1].AuthorName, cambios[1].AuthorHomeNode));
        Assert.Equal(10, JsonDocument.Parse(cambios[1].BeforeJson!).RootElement.GetProperty("DiscountPercent").GetDecimal());
        Assert.Equal(30, JsonDocument.Parse(cambios[1].AfterJson).RootElement.GetProperty("DiscountPercent").GetDecimal());
        Assert.Equal(30, (await lectura.Seasons.SingleAsync(x => x.Id == id, Ct)).DiscountPercent);
    }

    [Fact]
    public async Task Fallo_del_historial_revierte_el_cambio_de_descuento()
    {
        var id = Guid.NewGuid(); using var scope = fixture.Services.CreateScope();
        await using (var db = fixture.Open()) await Servicio(db, scope).SaveSeasonAsync(id, Temporada(), Ct);
        // El CHECK real del historial falla DESPUÉS de intentar el cambio de campaña.
        var auth = new Autoridad { Persona = new(0, "", "", "", AdminRole.Admin) };
        await using (var db = fixture.Open())
            await Assert.ThrowsAsync<DbUpdateException>(() => Servicio(db, scope, auth).SaveSeasonAsync(id, Temporada(1, 30), Ct));
        await using var lectura = fixture.Open();
        Assert.Equal(10, (await lectura.Seasons.SingleAsync(x => x.Id == id, Ct)).DiscountPercent);
        Assert.Equal(1, await lectura.SeasonChanges.CountAsync(x => x.SeasonId == id, Ct));
    }

    [Fact]
    public async Task Reintento_no_duplica_y_otro_contenido_no_sobrescribe()
    {
        await using var db = fixture.Open(); using var scope = fixture.Services.CreateScope(); var service = Servicio(db, scope);
        var id = Guid.NewGuid(); await service.SaveSeasonAsync(id, Temporada(), Ct);
        var input = new RequestInput(Guid.NewGuid(), id, Clave(), "Persona", "contacto", "Colegio", "Primero", "Cuaderno");
        var primero = JsonSerializer.Serialize(await service.SubmitAsync(input, Ct));
        db.ChangeTracker.Clear();
        Assert.Equal(primero, JsonSerializer.Serialize(await service.SubmitAsync(input, Ct)));
        await Rechaza(409, () => service.SubmitAsync(input with { Lines = "Lápiz" }, Ct));
        Assert.Equal(1, await db.Requests.CountAsync(x => x.RequestId == input.RequestId, Ct));
        Assert.Equal("Cuaderno", (await db.Requests.AsNoTracking().SingleAsync(x => x.RequestId == input.RequestId, Ct)).OriginalText);
    }

    [Fact]
    public async Task Lista_publica_filtra_fechas_y_publicacion_y_el_panel_exige_permiso()
    {
        using var scope = fixture.Services.CreateScope(); await using var db = fixture.Open(); var service = Servicio(db, scope);
        var visible = Guid.NewGuid(); var oculta = Guid.NewGuid(); var vencida = Guid.NewGuid();
        await service.SaveSeasonAsync(visible, Temporada(), Ct);
        await service.SaveSeasonAsync(oculta, Temporada() with { Published = false }, Ct);
        await service.SaveSeasonAsync(vencida, Temporada() with { StartsOn = new(2020, 1, 1), EndsOn = new(2020, 12, 31) }, Ct);
        var publicas = await service.SeasonsAsync(false, Ct);
        Assert.Contains(publicas, x => x.Id == visible);
        Assert.DoesNotContain(publicas, x => x.Id == oculta || x.Id == vencida);
        Assert.Contains(await service.SeasonsAsync(true, Ct), x => x.Id == oculta);
        await Rechaza(403, () => Servicio(db, scope, new() { Denegar = true }).SeasonsAsync(true, Ct));
        await Rechaza(409, () => service.SubmitAsync(new(Guid.NewGuid(), oculta, Clave(), "Persona", "contacto", "", "", "Cuaderno"), Ct));
        await Rechaza(400, () => service.SubmitAsync(new(Guid.NewGuid(), visible, "clave corta", "Persona", "contacto", "", "", "Cuaderno"), Ct));
    }

    [Fact]
    public async Task Bandeja_exige_permiso_y_enlace_publico_no_expone_contacto()
    {
        var (id, key) = await Solicitud(); using var scope = fixture.Services.CreateScope(); await using var db = fixture.Open();
        var service = Servicio(db, scope);
        Assert.Equal("999111222", (await service.InboxAsync(Ct)).Single(x => x.Id == id).Contact);
        var publica = await service.PublicAsync(key, Ct);
        Assert.Null(publica.Contact); Assert.Null(publica.ContactName);
        await Rechaza(404, () => service.PublicAsync(Clave(), Ct));
        await Rechaza(403, () => Servicio(db, scope, new() { Denegar = true }).InboxAsync(Ct));
    }

    [Fact]
    public async Task Productos_consulta_catalogo_real_y_rechaza_sin_permiso()
    {
        using var scope = fixture.Services.CreateScope();
        var catalog = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var producto = new Product { Id = Guid.NewGuid(), Name = "Cuaderno centinela escolar", Slug = $"centinela-{Guid.NewGuid():N}" };
        var item = new ProductItem { Id = Guid.NewGuid(), Product = producto };
        catalog.ProductItems.Add(item); await catalog.SaveChangesAsync(Ct);
        await using var db = fixture.Open();
        Assert.Contains(await Servicio(db, scope).ProductsAsync("centinela", Ct), x => x.ItemId == item.Id);
        await Rechaza(403, () => Servicio(db, scope, new() { Denegar = true }).ProductsAsync("centinela", Ct));
        producto.IsActive = false; await catalog.SaveChangesAsync(Ct);
        Assert.DoesNotContain(await Servicio(db, scope).ProductsAsync("centinela", Ct), x => x.ItemId == item.Id);
    }

    [Fact]
    public async Task Cotiza_descuento_congelado_rechaza_precio_invalido_y_version_obsoleta()
    {
        var (id, key) = await Solicitud(); using var scope = fixture.Services.CreateScope();
        var quote = new QuoteInput(1, [new("Cuaderno", "Cuaderno ofrecido", 2, 14.50m, null)], "Recojo en tienda");
        await using (var db = fixture.Open())
        {
            var service = Servicio(db, scope);
            await Rechaza(400, () => service.QuoteAsync(id, quote with { Lines = [quote.Lines[0] with { UnitPrice = -1 }] }, Ct));
            await Rechaza(409, () => Servicio(db, scope, moneda: new() { Acreditada = false }).QuoteAsync(id, quote, Ct));
            await service.QuoteAsync(id, quote, Ct);
        }
        await using (var db = fixture.Open()) await Rechaza(409, () => Servicio(db, scope).QuoteAsync(id, quote, Ct));
        await using var lectura = fixture.Open();
        var resultado = await Servicio(lectura, scope).PublicAsync(key, Ct);
        Assert.Equal(26.10m, resultado.Total); Assert.Equal("PEN", resultado.Currency); Assert.Equal(2, resultado.Version);
        Assert.Equal(1, await lectura.Events.CountAsync(x => x.RequestId == id, Ct));
    }

    [Fact]
    public async Task Aceptacion_rechaza_clave_ajena_y_version_obsoleta_sin_escribir()
    {
        var (id, key) = await Solicitud(); using var scope = fixture.Services.CreateScope();
        await using (var db = fixture.Open()) await Servicio(db, scope).QuoteAsync(id, new(1, [new("Cuaderno", "Cuaderno", 1, 10, null)], ""), Ct);
        await using (var db = fixture.Open())
        {
            var service = Servicio(db, scope);
            await Rechaza(404, () => service.AcceptAsync(Clave(), 2, Ct));
            await Rechaza(409, () => service.AcceptAsync(key, 1, Ct));
        }
        await using (var db = fixture.Open())
        {
            Assert.Equal("cotizada", (await Servicio(db, scope).PublicAsync(key, Ct)).Status);
            Assert.Equal(1, await db.Events.CountAsync(x => x.RequestId == id, Ct));
            await Servicio(db, scope).AcceptAsync(key, 2, Ct);
        }
        await using var lectura = fixture.Open();
        Assert.Equal("aceptada", (await Servicio(lectura, scope).PublicAsync(key, Ct)).Status);
        var evento = await lectura.Events.SingleAsync(x => x.RequestId == id && x.Action == "aceptada por enlace privado", Ct);
        Assert.Null(evento.AuthorName); Assert.Null(evento.AuthorLocalId); Assert.Null(evento.AuthorHomeNode);
    }

    [Fact]
    public async Task Estados_validos_guardan_autoria_y_rechazan_salto_y_version_obsoleta()
    {
        var (id, key) = await Solicitud(); using var scope = fixture.Services.CreateScope();
        await using (var db = fixture.Open())
        {
            await Rechaza(409, () => Servicio(db, scope).ChangeAsync(id, new(1, "entregada", ""), Ct));
            await Servicio(db, scope).ChangeAsync(id, new(1, "revision", "Revisando la lista"), Ct);
        }
        await using (var db = fixture.Open()) await Rechaza(409, () => Servicio(db, scope).ChangeAsync(id, new(1, "cancelada", ""), Ct));
        await using var lectura = fixture.Open();
        Assert.Equal("revision", (await Servicio(lectura, scope).PublicAsync(key, Ct)).Status);
        var evento = await lectura.Events.SingleAsync(x => x.RequestId == id, Ct);
        Assert.Equal((7, "Persona original", "nodo-original"), (evento.AuthorLocalId, evento.AuthorName, evento.AuthorHomeNode));
    }

    [Fact]
    public async Task Revocacion_dentro_de_transaccion_impide_guardar_campana()
    {
        await using var db = fixture.Open(); using var scope = fixture.Services.CreateScope(); var id = Guid.NewGuid();
        await Rechaza(403, () => Servicio(db, scope, new() { RevocarEnTransaccion = true }).SaveSeasonAsync(id, Temporada(), Ct));
        Assert.False(await db.Seasons.AnyAsync(x => x.Id == id, Ct));
        Assert.False(await db.SeasonChanges.AnyAsync(x => x.SeasonId == id, Ct));
    }

    private sealed class Autoridad : IModuleAuthorization
    {
        public AuthorizedAdmin Persona { get; set; } = new(7, "Persona original", "nodo-original", "persona@sillar.test", AdminRole.Admin);
        public bool Denegar { get; init; }
        public bool RevocarEnTransaccion { get; init; }
        public Task<AuthorizedAdmin> RequireAsync(string moduleCode, string operationCode, CancellationToken ct) =>
            Denegar ? throw new ModuleAccessDeniedException(403, "Permiso retirado.") : Task.FromResult(Persona);
        public Task<AuthorizedAdmin> RequireInTransactionAsync(string moduleCode, string operationCode, DbTransaction tx, CancellationToken ct)
        {
            Assert.NotNull(tx.Connection); Assert.Equal(System.Data.IsolationLevel.ReadCommitted, tx.IsolationLevel);
            if (RevocarEnTransaccion) throw new ModuleAccessDeniedException(403, "Permiso retirado durante la operación.");
            return RequireAsync(moduleCode, operationCode, ct);
        }
    }
    private sealed class Moneda : IInstallationCurrencyAuthority
    {
        public bool Acreditada { get; init; } = true;
        public Task<InstallationCurrencyReading> ReadAsync(CancellationToken ct) => Task.FromResult(new InstallationCurrencyReading(
            Acreditada ? InstallationCurrencyStatus.Accredited : InstallationCurrencyStatus.NotAttested,
            Acreditada ? new("PEN", 2) : null, "prueba", DateTimeOffset.UtcNow));
    }
}
