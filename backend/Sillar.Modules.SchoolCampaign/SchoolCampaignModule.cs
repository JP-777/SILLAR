using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sillar.Core.Contracts;
using Sillar.Shared.Modularity;
using Sillar.Shared.Data.Modularity;
namespace Sillar.Modules.SchoolCampaign;
public sealed class SchoolCampaignModule:IModule,IModuleMigrations {
 static readonly MigracionesDeContexto<SchoolDbContext> Migrations=new(cs=>new(PersistenciaDeModulo.Opciones<SchoolDbContext>(cs,SchoolDbContext.Schema,SchoolDbContext.History)),SchoolDbContext.History);
 public string Code=>"school_campaign";public string Schema=>SchoolDbContext.Schema;public string DisplayName=>"Campaña Escolar";public string Description=>"Listas escolares, cotizaciones y atención de temporada.";public string Version=>"1.0.0";public int DisplayOrder=>180;
 public string[] HardDependencies=>["core","catalog"];public string[] SoftDependencies=>[];
 public IReadOnlyList<ModuleOperation> Operations=>[new("read","Consultar listas escolares",AdminRole.Editor),new("manage","Atender y cotizar listas",AdminRole.Editor),new("configure","Configurar campañas y ofertas",AdminRole.Admin)];
 public string MigrationsHistoryTable=>Migrations.MigrationsHistoryTable;
 public IReadOnlyList<string> KnownMigrations(string cs)=>Migrations.KnownMigrations(cs);
 public Task<IReadOnlyList<string>> AppliedMigrationsAsync(string cs,CancellationToken ct)=>Migrations.AppliedMigrationsAsync(cs,ct);
 public Task ApplyMigrationsAsync(string cs,CancellationToken ct)=>Migrations.ApplyMigrationsAsync(cs,ct);
 public void RegisterServices(IServiceCollection services,IConfiguration config){var cs=config.GetConnectionString("Default")??throw new InvalidOperationException("Falta la conexión de Campaña Escolar.");services.AddDbContext<SchoolDbContext>(o=>PersistenciaDeModulo.Configurar(o,cs,Schema,SchoolDbContext.History));services.AddScoped<SchoolService>();}
 public void MapEndpoints(IEndpointRouteBuilder routes){
  var pub=routes.MapGroup("/api/school-campaign");pub.MapGet("/seasons",(SchoolService s,CancellationToken ct)=>s.SeasonsAsync(false,ct));
  pub.MapPost("/requests",(RequestInput i,SchoolService s,CancellationToken ct)=>s.SubmitAsync(i,ct));
  pub.MapGet("/requests/{key}",(string key,SchoolService s,CancellationToken ct)=>s.PublicAsync(key,ct));
  pub.MapPost("/requests/{key}/accept",async(string key,VersionInput i,SchoolService s,CancellationToken ct)=>{await s.AcceptAsync(key,i.ExpectedVersion,ct);return Results.NoContent();});
  var admin=routes.MapGroup("/api/admin/school-campaign").RequireAuthorization(AdminRole.Editor).AddEndpointFilter<CsrfEndpointFilter>();
  admin.MapGet("/seasons",(SchoolService s,CancellationToken ct)=>s.SeasonsAsync(true,ct));
  admin.MapPut("/seasons/{id:guid}",async(Guid id,SeasonInput i,SchoolService s,CancellationToken ct)=>{await s.SaveSeasonAsync(id,i,ct);return Results.NoContent();});
  admin.MapGet("/requests",(SchoolService s,CancellationToken ct)=>s.InboxAsync(ct));
  admin.MapGet("/products",(string text,SchoolService s,CancellationToken ct)=>s.ProductsAsync(text,ct));
  admin.MapPut("/requests/{id:guid}/quote",async(Guid id,QuoteInput i,SchoolService s,CancellationToken ct)=>{await s.QuoteAsync(id,i,ct);return Results.NoContent();});
  admin.MapPost("/requests/{id:guid}/status",async(Guid id,StatusInput i,SchoolService s,CancellationToken ct)=>{await s.ChangeAsync(id,i,ct);return Results.NoContent();});
 }
 public sealed record VersionInput(long ExpectedVersion);
}
