using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sillar.Modules.Sales.Migrations
{
    /// <inheritdoc />
    public partial class ConfirmacionDurableDeCarrito : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "checkout_request_id",
                schema: "sales",
                table: "orders",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "checkout_key",
                schema: "sales",
                table: "carts",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.CreateIndex(
                name: "uq_orders_customer_checkout",
                schema: "sales",
                table: "orders",
                columns: new[] { "customer_id", "checkout_request_id" },
                unique: true,
                filter: "checkout_request_id IS NOT NULL");

            migrationBuilder.Sql("""
                CREATE FUNCTION sales.proteger_confirmacion_carrito() RETURNS trigger LANGUAGE plpgsql AS $body$
                BEGIN
                    IF TG_OP = 'DELETE' THEN
                        IF OLD.checkout_request_id IS NOT NULL THEN
                            RAISE EXCEPTION 'El pedido conserva la identidad de una confirmación; no puede borrarse.' USING ERRCODE='23514';
                        END IF;
                        RETURN OLD;
                    END IF;
                    IF NEW.checkout_request_id IS DISTINCT FROM OLD.checkout_request_id OR
                       (OLD.checkout_request_id IS NOT NULL AND NEW.customer_id IS DISTINCT FROM OLD.customer_id) THEN
                        RAISE EXCEPTION 'La identidad y el titular de una confirmación son inmutables.' USING ERRCODE='23514';
                    END IF;
                    RETURN NEW;
                END $body$;
                CREATE TRIGGER orders_confirmacion_inmutable BEFORE UPDATE OR DELETE ON sales.orders
                    FOR EACH ROW EXECUTE FUNCTION sales.proteger_confirmacion_carrito();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $guard$ BEGIN
                    IF EXISTS (SELECT 1 FROM sales.orders WHERE checkout_request_id IS NOT NULL) THEN
                        RAISE EXCEPTION 'No se puede retirar la identidad de confirmaciones ya registradas.';
                    END IF;
                END $guard$;
                DROP TRIGGER orders_confirmacion_inmutable ON sales.orders;
                DROP FUNCTION sales.proteger_confirmacion_carrito();
                """);
            migrationBuilder.DropIndex(
                name: "uq_orders_customer_checkout",
                schema: "sales",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "checkout_request_id",
                schema: "sales",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "checkout_key",
                schema: "sales",
                table: "carts");
        }
    }
}
