using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Sillar.Core.Contracts;
using Sillar.Modules.Catalog.Contracts;
namespace Sillar.Modules.SchoolCampaign;
public sealed record SeasonInput(string Title,string Description,DateOnly StartsOn,DateOnly EndsOn,decimal DiscountPercent,bool Published,long ExpectedVersion);
public sealed record RequestInput(Guid RequestId,Guid SeasonId,string AccessKey,string ContactName,string Contact,string School,string Grade,string Lines);
public sealed record SchoolLine(string Requested,string Description,int Quantity,decimal? UnitPrice,Guid? ItemId,bool Unavailable=false);
public sealed record QuoteInput(long ExpectedVersion,SchoolLine[] Lines,string Notes);
public sealed record StatusInput(long ExpectedVersion,string Status,string Notes);
public sealed record SchoolDetail(Guid Id,string Code,string SeasonTitle,string Status,string School,string Grade,string OriginalText,
 SchoolLine[] Lines,decimal DiscountPercent,string? Currency,decimal? Total,string Notes,long Version,DateTimeOffset CreatedAt,string? ContactName,string? Contact);
public sealed class SchoolService(SchoolDbContext db,IModuleAuthorization auth,ICatalogService catalog,IInstallationCurrencyAuthority currency,TimeProvider clock){
 static readonly TimeZoneInfo Lima=TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
 DateOnly Today=>DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(),Lima).DateTime);
 static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
 static void Demand(bool condition,string message,int code=400){if(!condition)throw new ModuleAccessDeniedException(code,message);}
 Task<AuthorizedAdmin> Author(string op,CancellationToken ct)=> db.Database.CurrentTransaction is {} tx?auth.RequireInTransactionAsync("school_campaign",op,tx.GetDbTransaction(),ct):auth.RequireAsync("school_campaign",op,ct);
 public async Task<IReadOnlyList<Season>> SeasonsAsync(bool admin,CancellationToken ct){if(admin)await Author("read",ct);var today=Today;return await db.Seasons.AsNoTracking().Where(x=>admin||(x.Published&&x.StartsOn<=today&&x.EndsOn>=today)).OrderByDescending(x=>x.StartsOn).Take(100).ToListAsync(ct);}
 public async Task SaveSeasonAsync(Guid id,SeasonInput input,CancellationToken ct){await Author("configure",ct);input=input with{Description=input.Description??""};Demand(id!=Guid.Empty&&!string.IsNullOrWhiteSpace(input.Title)&&input.Title.Length<=150&&input.Description.Length<=4000&&input.StartsOn<=input.EndsOn&&input.DiscountPercent>=0&&input.DiscountPercent<=100&&decimal.Round(input.DiscountPercent,2)==input.DiscountPercent,"Revisa el nombre, las fechas y el descuento (0 a 100 %).");
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
  var season=await db.Seasons.FromSqlInterpolated($"SELECT * FROM school_campaign.seasons WHERE id={id} FOR UPDATE").SingleOrDefaultAsync(ct);
  var actor=await Author("configure",ct);
  var before=season is null?null:JsonSerializer.Serialize(season);
  if(season is null){Demand(input.ExpectedVersion==0,"La campaña no existe.",404);season=new(){Id=id};db.Seasons.Add(season);}Demand(season.Version==input.ExpectedVersion,"La campaña cambió. Actualiza antes de guardar.",409);
  season.Title=input.Title.Trim();season.Description=input.Description.Trim();season.StartsOn=input.StartsOn;season.EndsOn=input.EndsOn;season.DiscountPercent=input.DiscountPercent;season.Published=input.Published;season.Version++;
  db.SeasonChanges.Add(new(){Id=Guid.CreateVersion7(),SeasonId=id,Version=season.Version,AuthorName=actor.DisplayName,AuthorLocalId=actor.LocalId,AuthorHomeNode=actor.HomeNode,At=clock.GetUtcNow(),BeforeJson=before,AfterJson=JsonSerializer.Serialize(season)});
  await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
 }
 public async Task<object> SubmitAsync(RequestInput input,CancellationToken ct){
  input=input with{School=input.School??"",Grade=input.Grade??""};
  Demand(input.RequestId!=Guid.Empty&&input.AccessKey?.Length==64&&input.AccessKey.All(Uri.IsHexDigit),"No se pudo identificar el envío. Actualiza el formulario.");
  Demand(!string.IsNullOrWhiteSpace(input.ContactName)&&input.ContactName.Length<=150&&!string.IsNullOrWhiteSpace(input.Contact)&&input.Contact.Length<=200&&input.School.Length<=200&&input.Grade.Length<=100,"Indica tu nombre y un teléfono o correo para contactarte.");
  Demand(!string.IsNullOrWhiteSpace(input.Lines)&&input.Lines.Length<=12000,"Escribe la lista (hasta 12 000 caracteres).");var lines=input.Lines.Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0).ToArray();Demand(lines.Length<=100&&lines.All(x=>x.Length<=500),"La lista admite hasta 100 líneas de 500 caracteres.");
  var hash=Hash(input.AccessKey!);await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);
  // Serializa reintentos del mismo formulario sin duplicar la solicitud.
  await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtextextended({input.RequestId.ToString()},0))",ct);
  var old=await db.Requests.SingleOrDefaultAsync(x=>x.RequestId==input.RequestId,ct);
  if(old is not null){Demand(old.AccessHash==hash&&old.OriginalText==input.Lines.Trim()&&old.ContactName==input.ContactName.Trim()&&old.Contact==input.Contact.Trim()&&old.SeasonId==input.SeasonId&&old.School==input.School.Trim()&&old.Grade==input.Grade.Trim(),"Este envío ya contiene otra lista. Consulta la solicitud recibida.",409);return new{old.Code,accessKey=input.AccessKey};}
  var today=Today;var season=await db.Seasons.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==input.SeasonId&&x.Published&&x.StartsOn<=today&&x.EndsOn>=today,ct);Demand(season is not null,"La campaña ya no recibe solicitudes.",409);
  var id=Guid.CreateVersion7();var request=new SchoolRequest{Id=id,RequestId=input.RequestId,SeasonId=season!.Id,SeasonTitle=season.Title,AccessHash=hash,Code=$"LE-{today.Year}-{Convert.ToHexString(RandomNumberGenerator.GetBytes(5))}",ContactName=input.ContactName.Trim(),Contact=input.Contact.Trim(),School=input.School.Trim(),Grade=input.Grade.Trim(),OriginalText=input.Lines.Trim(),DiscountPercent=season.DiscountPercent,CreatedAt=clock.GetUtcNow(),Version=1,LinesJson=JsonSerializer.Serialize(lines.Select(x=>new SchoolLine(x,x,1,null,null)))};
  db.Requests.Add(request);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);return new{request.Code,accessKey=input.AccessKey};
 }
 static SchoolDetail Detail(SchoolRequest r,bool admin)=>new(r.Id,r.Code,r.SeasonTitle,r.Status,r.School,r.Grade,r.OriginalText,JsonSerializer.Deserialize<SchoolLine[]>(r.LinesJson)??[],r.DiscountPercent,r.Currency,r.Total,r.Notes,r.Version,r.CreatedAt,admin?r.ContactName:null,admin?r.Contact:null);
 public async Task<IReadOnlyList<SchoolDetail>> InboxAsync(CancellationToken ct){await Author("read",ct);return (await db.Requests.AsNoTracking().OrderByDescending(x=>x.CreatedAt).Take(200).ToListAsync(ct)).Select(x=>Detail(x,true)).ToArray();}
 public async Task<SchoolDetail> PublicAsync(string key,CancellationToken ct){Demand(key.Length==64,"La solicitud no existe.",404);var hash=Hash(key);var row=await db.Requests.AsNoTracking().SingleOrDefaultAsync(x=>x.AccessHash==hash,ct);Demand(row is not null,"La solicitud no existe.",404);return Detail(row!,false);}
 public async Task<IReadOnlyList<ItemSnapshot>> ProductsAsync(string text,CancellationToken ct){await Author("manage",ct);return await catalog.BuscarAsync(text,15,ct);}
 public async Task QuoteAsync(Guid id,QuoteInput input,CancellationToken ct){
  await Author("manage",ct);input=input with{Notes=input.Notes??"",Lines=input.Lines??[]};Demand(input.Notes.Length<=3000&&input.Lines.Length is >0 and <=100,"Revisa el detalle de la cotización.");
  var reading=await currency.ReadAsync(ct);Demand(reading.IsAccredited&&reading.Currency is not null,"Configura la moneda de la tienda antes de cotizar.",409);
  // Validar referencias mediante el contrato del catálogo, nunca consultando sus tablas.
  foreach(var line in input.Lines){Demand(line is not null&&line.Quantity is >0 and <=999&&!string.IsNullOrWhiteSpace(line.Description)&&line.Description.Length<=500&& (line.Unavailable||line.UnitPrice is >=0 and <=999999)&& (line.UnitPrice is null||decimal.Round(line.UnitPrice.Value,2)==line.UnitPrice),"Cada línea necesita una cantidad, descripción y precio válido, o marcarse no disponible.");if(line!.ItemId is {} item)Demand(await catalog.ItemExisteYEstaActivoAsync(item,ct),"Un producto elegido ya no está activo. Revisa la selección.",409);}
  Demand(input.Lines.Any(x=>!x.Unavailable),"Incluye al menos una línea disponible en la cotización.");
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);var r=await Lock(id,ct);var actor=await Author("manage",ct);
  Demand(r.Version==input.ExpectedVersion,"La solicitud cambió. Actualiza para continuar.",409);Demand(r.Status is "recibida" or "revision" or "cotizada","Esta solicitud ya no admite una nueva cotización.",409);
  var original=JsonSerializer.Deserialize<SchoolLine[]>(r.LinesJson)!;Demand(original.Length==input.Lines.Length,"Conserva todas las líneas solicitadas; marca las que no están disponibles.");
  var sanitized=input.Lines.Select((x,i)=>x with{Requested=original[i].Requested,Description=x.Description.Trim(),UnitPrice=x.Unavailable?null:x.UnitPrice}).ToArray();
  r.LinesJson=JsonSerializer.Serialize(sanitized);r.Currency??=reading.Currency!.Code;r.Total=decimal.Round(sanitized.Where(x=>!x.Unavailable).Sum(x=>x.Quantity*x.UnitPrice!.Value)*(1-r.DiscountPercent/100),2,MidpointRounding.AwayFromZero);r.Notes=input.Notes.Trim();r.Status="cotizada";r.Version++;Event(r,"cotizada",actor,r.LinesJson);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
 }
 public async Task ChangeAsync(Guid id,StatusInput input,CancellationToken ct){input=input with{Notes=input.Notes??""};await Author("manage",ct);Demand(input.Notes.Length<=3000,"La nota admite hasta 3000 caracteres.");await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);var r=await Lock(id,ct);var actor=await Author("manage",ct);Demand(r.Version==input.ExpectedVersion,"La solicitud cambió. Actualiza para continuar.",409);
  var valid=input.Status switch{"revision"=>r.Status=="recibida","aceptada"=>r.Status=="cotizada","lista"=>r.Status=="aceptada","entregada"=>r.Status=="lista","cancelada"=>r.Status is not("entregada" or "cancelada"),_=>false};Demand(valid,"Ese cambio no está disponible para el estado actual.",409);r.Status=input.Status;r.Notes=input.Notes.Trim();r.Version++;Event(r,input.Status,actor,input.Notes);await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);
 }
 public async Task AcceptAsync(string key,long version,CancellationToken ct){Demand(key.Length==64,"La solicitud no existe.",404);var hash=Hash(key);await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted,ct);var r=await db.Requests.FromSqlInterpolated($"SELECT * FROM school_campaign.requests WHERE access_hash={hash} FOR UPDATE").SingleOrDefaultAsync(ct);Demand(r is not null,"La solicitud no existe.",404);Demand(r!.Version==version&&r.Status=="cotizada","La cotización cambió. Actualiza antes de aceptarla.",409);r.Status="aceptada";r.Version++;Event(r,"aceptada por enlace privado",null,"Aceptación del presupuesto; pendiente de coordinación con la tienda.");await db.SaveChangesAsync(ct);await tx.CommitAsync(ct);}
 Task<SchoolRequest> Lock(Guid id,CancellationToken ct)=>ReadLock(id,ct);
 async Task<SchoolRequest> ReadLock(Guid id,CancellationToken ct)=>await db.Requests.FromSqlInterpolated($"SELECT * FROM school_campaign.requests WHERE id={id} FOR UPDATE").SingleOrDefaultAsync(ct)??throw new ModuleAccessDeniedException(404,"La solicitud no existe.");
 void Event(SchoolRequest r,string action,AuthorizedAdmin? actor,string detail)=>db.Events.Add(new(){Id=Guid.CreateVersion7(),RequestId=r.Id,Action=action,AuthorName=actor?.DisplayName,AuthorLocalId=actor?.LocalId,AuthorHomeNode=actor?.HomeNode,At=clock.GetUtcNow(),Detail=detail});
}
