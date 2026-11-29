using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Sillar.Modules.Sales.Migrations
{
    /// <inheritdoc />
    public partial class ConfiguracionDeCompraYSerieAnual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "checkout_settings",
                schema: "sales",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    payment_due_hours = table.Column<int>(type: "integer", nullable: false, defaultValue: 48),
                    yape_phone = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    yape_holder = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payment_instructions = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    version = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checkout_settings", x => x.id);
                    table.CheckConstraint("ck_checkout_settings_hours", "payment_due_hours BETWEEN 1 AND 720");
                    table.CheckConstraint("ck_checkout_settings_singleton", "id = 1");
                    table.CheckConstraint("ck_checkout_settings_yape", "(yape_phone IS NULL AND yape_holder IS NULL) OR (yape_phone IS NOT NULL AND yape_phone ~ '^9[0-9]{8}$' AND yape_holder IS NOT NULL AND btrim(yape_holder) <> '')");
                });

            migrationBuilder.CreateTable(
                name: "checkout_settings_changes",
                schema: "sales",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    version = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_due_hours = table.Column<int>(type: "integer", nullable: false),
                    yape_phone = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    yape_holder = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    payment_instructions = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    actor_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    actor_local_id = table.Column<int>(type: "integer", nullable: false),
                    actor_home_node = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    changed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checkout_settings_changes", x => x.id);
                    table.CheckConstraint("ck_checkout_settings_changes_actor", "btrim(actor_name) <> '' AND actor_local_id > 0 AND btrim(actor_home_node) <> ''");
                });

            migrationBuilder.CreateIndex(
                name: "IX_checkout_settings_changes_version",
                schema: "sales",
                table: "checkout_settings_changes",
                column: "version",
                unique: true);
            migrationBuilder.Sql("""
                INSERT INTO sales.checkout_settings(id) VALUES (1);
                CREATE FUNCTION sales.proteger_historial_configuracion() RETURNS trigger LANGUAGE plpgsql AS $guard$
                BEGIN
                    RAISE EXCEPTION 'El historial de configuración es inmutable.' USING ERRCODE = '23514';
                END $guard$;
                CREATE TRIGGER checkout_settings_changes_inmutable BEFORE UPDATE OR DELETE ON sales.checkout_settings_changes
                    FOR EACH ROW EXECUTE FUNCTION sales.proteger_historial_configuracion();
                """);

            // Conserva todas las series históricas. La nueva serie parte del máximo ya
            // conservado por año; no renumera pedidos ni confunde reinicio con instalación nueva.
            migrationBuilder.Sql("""
                DO $series$
                BEGIN
                    IF EXISTS (SELECT 1 FROM sales.orders,
                        LATERAL regexp_match(order_code, '(?:^|-)([2-9][0-9]{3})-([0-9]{4,})$') AS code
                        WHERE code[2]::numeric > 2147483646) THEN
                        RAISE EXCEPTION 'El correlativo existente supera la capacidad de la serie; no se migró la numeración.';
                    END IF;
                    INSERT INTO sales.order_series(node_code, year, last_number)
                    SELECT 'instalacion-web', year, max(number)
                    FROM (
                        SELECT year, last_number AS number FROM sales.order_series
                        UNION ALL
                        SELECT code[1]::int AS year, code[2]::int AS number FROM sales.orders,
                            LATERAL regexp_match(order_code, '(?:^|-)([2-9][0-9]{3})-([0-9]{4,})$') AS code
                    ) AS anteriores
                    WHERE year BETWEEN 2000 AND 9999
                    GROUP BY year
                    ON CONFLICT (node_code, year) DO UPDATE SET last_number = GREATEST(sales.order_series.last_number, EXCLUDED.last_number);
                END $series$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $guard$
                BEGIN
                    IF EXISTS (SELECT 1 FROM sales.checkout_settings_changes)
                        OR EXISTS (SELECT 1 FROM sales.orders WHERE order_code ~ '^[2-9][0-9]{3}-[0-9]{4,}$') THEN
                        RAISE EXCEPTION 'No se puede revertir con configuración editada o pedidos de la serie anual; conserva su evidencia.';
                    END IF;
                END $guard$;
                """);
            migrationBuilder.DropTable(
                name: "checkout_settings",
                schema: "sales");

            migrationBuilder.DropTable(
                name: "checkout_settings_changes",
                schema: "sales");
            migrationBuilder.Sql("DROP FUNCTION sales.proteger_historial_configuracion();");
            // No se borra un contador conservado: una reversión vacía no consume ni reinicia números.
        }
    }
}
