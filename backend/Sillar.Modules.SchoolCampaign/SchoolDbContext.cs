using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Sillar.Shared.Configuration;
namespace Sillar.Modules.SchoolCampaign;
public sealed class Season {
 public Guid Id {get;set;} public string Title {get;set;}=""; public string Description {get;set;}="";
 public DateOnly StartsOn {get;set;} public DateOnly EndsOn {get;set;} public decimal DiscountPercent {get;set;}
 public bool Published {get;set;} public long Version {get;set;}
}
public sealed class SchoolRequest {
 public Guid Id {get;set;} public Guid RequestId {get;set;} public Guid SeasonId {get;set;}
 public string Code {get;set;}=""; public string AccessHash {get;set;}=""; public string SeasonTitle {get;set;}="";
 public string ContactName {get;set;}=""; public string Contact {get;set;}=""; public string School {get;set;}=""; public string Grade {get;set;}="";
 public string OriginalText {get;set;}=""; public string LinesJson {get;set;}="[]"; public decimal DiscountPercent {get;set;}
 public string Status {get;set;}="recibida"; public string? Currency {get;set;} public decimal? Total {get;set;}
 public string Notes {get;set;}=""; public DateTimeOffset CreatedAt {get;set;} public long Version {get;set;}
}
public sealed class SchoolEvent {
 public Guid Id {get;set;} public Guid RequestId {get;set;} public string Action {get;set;}="";
 public string? AuthorName {get;set;} public int? AuthorLocalId {get;set;} public string? AuthorHomeNode {get;set;}
 public DateTimeOffset At {get;set;} public string Detail {get;set;}="";
}
public sealed class SeasonChange {
 public Guid Id {get;set;} public Guid SeasonId {get;set;} public long Version {get;set;}
 public string AuthorName {get;set;}=""; public int AuthorLocalId {get;set;} public string AuthorHomeNode {get;set;}="";
 public DateTimeOffset At {get;set;} public string? BeforeJson {get;set;} public string AfterJson {get;set;}="";
}
public sealed class SchoolDbContext(DbContextOptions<SchoolDbContext> options):DbContext(options){
 public const string Schema="school_campaign"; public const string History="__migrations";
 public DbSet<Season> Seasons=>Set<Season>(); public DbSet<SchoolRequest> Requests=>Set<SchoolRequest>(); public DbSet<SchoolEvent> Events=>Set<SchoolEvent>();
 public DbSet<SeasonChange> SeasonChanges=>Set<SeasonChange>();
 protected override void OnModelCreating(ModelBuilder b){
  b.HasDefaultSchema(Schema); b.Entity<Season>().ToTable("seasons"); b.Entity<SchoolRequest>().ToTable("requests"); b.Entity<SchoolEvent>().ToTable("events");
  b.Entity<SeasonChange>().ToTable("season_changes", t=>t.HasCheckConstraint("ck_season_changes_author", "author_local_id > 0 AND btrim(author_name) <> '' AND btrim(author_home_node) <> ''"));
  b.Entity<SeasonChange>().HasOne<Season>().WithMany().HasForeignKey(x=>x.SeasonId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<SeasonChange>().HasIndex(x=>new{x.SeasonId,x.Version}).IsUnique();
  b.Entity<SeasonChange>().Property(x=>x.BeforeJson).HasColumnType("jsonb");
  b.Entity<SeasonChange>().Property(x=>x.AfterJson).HasColumnType("jsonb");
  b.Entity<Season>().Property(x=>x.Version).IsConcurrencyToken(); b.Entity<SchoolRequest>().Property(x=>x.Version).IsConcurrencyToken();
  b.Entity<Season>().Property(x=>x.DiscountPercent).HasPrecision(5,2); b.Entity<SchoolRequest>().Property(x=>x.DiscountPercent).HasPrecision(5,2);
  b.Entity<SchoolRequest>().Property(x=>x.Total).HasPrecision(14,2); b.Entity<SchoolRequest>().Property(x=>x.LinesJson).HasColumnType("jsonb");
  b.Entity<SchoolRequest>().HasIndex(x=>x.Code).IsUnique(); b.Entity<SchoolRequest>().HasIndex(x=>x.RequestId).IsUnique(); b.Entity<SchoolRequest>().HasIndex(x=>x.AccessHash).IsUnique();
  b.Entity<SchoolRequest>().HasOne<Season>().WithMany().HasForeignKey(x=>x.SeasonId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<SchoolEvent>().HasOne<SchoolRequest>().WithMany().HasForeignKey(x=>x.RequestId).OnDelete(DeleteBehavior.Restrict);
  foreach(var entity in b.Model.GetEntityTypes()) foreach(var prop in entity.GetProperties()) prop.SetColumnName(System.Text.RegularExpressions.Regex.Replace(prop.Name,"([a-z0-9])([A-Z])","$1_$2").ToLowerInvariant());
 }
}
public sealed class SchoolDbContextFactory:IDesignTimeDbContextFactory<SchoolDbContext>{
 public SchoolDbContext CreateDbContext(string[] args){DotEnv.Load();var cs=Environment.GetEnvironmentVariable("ConnectionStrings__Default")??throw new InvalidOperationException("Falta la conexión del instalador.");return new(new DbContextOptionsBuilder<SchoolDbContext>().UseNpgsql(cs,o=>o.MigrationsHistoryTable(SchoolDbContext.History,SchoolDbContext.Schema)).Options);}
}
