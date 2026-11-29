using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sillar.Modules.Sales.Migrations
{
    /// <inheritdoc />
    public partial class AvisosDePagoDelCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "payment_notice_id",
                schema: "sales",
                table: "order_status_changes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "order_payment_notices",
                schema: "sales",
                columns: table => new
                {
                    order_payment_notice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    reported_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    was_late = table.Column<bool>(type: "boolean", nullable: false),
                    reported_by_name = table.Column<string>(type: "text", nullable: false),
                    reported_by_customer_account_local_id = table.Column<int>(type: "integer", nullable: false),
                    reported_by_customer_account_home_node = table.Column<string>(type: "text", nullable: false),
                    origin_node = table.Column<string>(type: "text", nullable: false),
                    row_version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_payment_notices", x => x.order_payment_notice_id);
                    table.UniqueConstraint("uq_order_payment_notices_order_identity", x => new { x.order_id, x.order_payment_notice_id });
                    table.CheckConstraint("ck_order_payment_notices_author", "btrim(reported_by_name) <> '' AND reported_by_customer_account_local_id > 0 AND btrim(reported_by_customer_account_home_node) <> ''");
                    table.CheckConstraint("ck_order_payment_notices_reference", "reference IS NULL OR btrim(reference) <> ''");
                    table.CheckConstraint("ck_order_payment_notices_request", "request_id <> '00000000-0000-0000-0000-000000000000'");
                    table.ForeignKey(
                        name: "fk_order_payment_notices_order",
                        column: x => x.order_id,
                        principalSchema: "sales",
                        principalTable: "orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_status_changes_order_id_payment_notice_id",
                schema: "sales",
                table: "order_status_changes",
                columns: new[] { "order_id", "payment_notice_id" });

            migrationBuilder.CreateIndex(
                name: "uq_order_payment_notices_request",
                schema: "sales",
                table: "order_payment_notices",
                columns: new[] { "order_id", "request_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_order_status_changes_payment_notice",
                schema: "sales",
                table: "order_status_changes",
                columns: new[] { "order_id", "payment_notice_id" },
                principalSchema: "sales",
                principalTable: "order_payment_notices",
                principalColumns: new[] { "order_id", "order_payment_notice_id" },
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.Sql("""
                CREATE FUNCTION sales.proteger_aviso_de_pago() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                  IF TG_TABLE_NAME = 'order_payment_notices' THEN
                    IF TG_OP = 'DELETE' THEN
                      RAISE EXCEPTION 'El aviso del cliente se conserva como evidencia.' USING ERRCODE = '23514';
                    END IF;
                    IF (to_jsonb(OLD) - 'updated_at' - 'row_version') IS DISTINCT FROM
                       (to_jsonb(NEW) - 'updated_at' - 'row_version') THEN
                      RAISE EXCEPTION 'El aviso del cliente y su autoría son inmutables.' USING ERRCODE = '23514';
                    END IF;
                  ELSE
                    IF TG_OP = 'DELETE' THEN
                      IF OLD.payment_notice_id IS NOT NULL THEN
                        RAISE EXCEPTION 'Se conserva el cambio provocado por el aviso del cliente.' USING ERRCODE = '23514';
                      END IF;
                      RETURN OLD;
                    END IF;
                    IF OLD.payment_notice_id IS DISTINCT FROM NEW.payment_notice_id THEN
                      RAISE EXCEPTION 'El vínculo del historial con su aviso es inmutable.' USING ERRCODE = '23514';
                    END IF;
                  END IF;
                  RETURN NEW;
                END $$;
                CREATE TRIGGER trg_order_payment_notices_inmutable BEFORE UPDATE OR DELETE ON sales.order_payment_notices
                  FOR EACH ROW EXECUTE FUNCTION sales.proteger_aviso_de_pago();
                CREATE TRIGGER trg_order_status_changes_aviso BEFORE UPDATE OR DELETE ON sales.order_status_changes
                  FOR EACH ROW EXECUTE FUNCTION sales.proteger_aviso_de_pago();
                CREATE TRIGGER trg_order_payment_notices_set_updated_at BEFORE UPDATE ON sales.order_payment_notices
                  FOR EACH ROW EXECUTE FUNCTION sales.set_updated_at();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $guarda$ BEGIN
                  IF EXISTS (SELECT 1 FROM sales.order_payment_notices) THEN
                    RAISE EXCEPTION 'No se retiran los avisos de pago mientras exista evidencia del cliente.' USING ERRCODE = '55000';
                  END IF;
                END $guarda$;
                DROP TRIGGER trg_order_status_changes_aviso ON sales.order_status_changes;
                DROP TRIGGER trg_order_payment_notices_inmutable ON sales.order_payment_notices;
                DROP FUNCTION sales.proteger_aviso_de_pago();
                """);
            migrationBuilder.DropForeignKey(
                name: "fk_order_status_changes_payment_notice",
                schema: "sales",
                table: "order_status_changes");

            migrationBuilder.DropTable(
                name: "order_payment_notices",
                schema: "sales");

            migrationBuilder.DropIndex(
                name: "IX_order_status_changes_order_id_payment_notice_id",
                schema: "sales",
                table: "order_status_changes");

            migrationBuilder.DropColumn(
                name: "payment_notice_id",
                schema: "sales",
                table: "order_status_changes");
        }
    }
}
