using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Sillar.Modules.Assistant.Data.Migrations;
[DbContext(typeof(AssistantDbContext))]
[Migration("20261129233500_AutoriaEditorialWeb")]
public sealed class AutoriaEditorialWeb : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE assistant.editorial_changes (
          id uuid PRIMARY KEY, article_id uuid NOT NULL REFERENCES assistant.knowledge_articles(id) ON DELETE RESTRICT,
          version bigint NOT NULL, action text NOT NULL, author_name text NOT NULL CHECK(btrim(author_name)<>''),
          author_local_id integer NOT NULL CHECK(author_local_id>0), author_home_node text NOT NULL CHECK(btrim(author_home_node)<>''),
          happened_at timestamptz NOT NULL, UNIQUE(article_id,version)
        );
        CREATE FUNCTION assistant.conservar_cambio_editorial() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN RAISE EXCEPTION 'La historia editorial y su autoría se conservan.' USING ERRCODE='23514'; END $$;
        CREATE TRIGGER editorial_changes_inmutable BEFORE UPDATE OR DELETE ON assistant.editorial_changes
          FOR EACH ROW EXECUTE FUNCTION assistant.conservar_cambio_editorial();
        """);
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TABLE assistant.editorial_changes;
        DROP FUNCTION assistant.conservar_cambio_editorial();
        """);
}
