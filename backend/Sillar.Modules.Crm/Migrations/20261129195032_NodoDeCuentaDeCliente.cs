using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sillar.Modules.Crm.Migrations
{
    /// <inheritdoc />
    public partial class NodoDeCuentaDeCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "home_node",
                schema: "crm",
                table: "customer_accounts",
                type: "text",
                nullable: true);

            // Las cuentas anteriores no se atribuyen al origen de su ficha ni a un valor supuesto.
            migrationBuilder.Sql("""
                ALTER TABLE crm.customer_accounts DISABLE TRIGGER trg_customer_accounts_set_updated_at;
                DO $relleno$
                DECLARE nodo text := nullif(btrim(current_setting('sillar.node_code', true)), '');
                BEGIN
                  IF EXISTS (SELECT 1 FROM crm.customer_accounts WHERE home_node IS NULL) AND nodo IS NULL THEN
                    RAISE EXCEPTION 'No se puede atribuir el nodo de las cuentas de cliente existentes: falta el nodo explícito de esta instalación.'
                      USING ERRCODE = '22023', HINT = 'Configura Sillar__Node__Code y repite la migración. No se ha modificado ninguna cuenta.';
                  END IF;
                  UPDATE crm.customer_accounts SET home_node = nodo WHERE home_node IS NULL;
                END $relleno$;
                ALTER TABLE crm.customer_accounts ENABLE TRIGGER trg_customer_accounts_set_updated_at;
                """);
            migrationBuilder.AlterColumn<string>(name: "home_node", schema: "crm", table: "customer_accounts",
                type: "text", nullable: false, oldClrType: typeof(string), oldType: "text", oldNullable: true);
            migrationBuilder.Sql("""
                CREATE FUNCTION crm.proteger_nodo_de_cuenta() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                  IF OLD.home_node IS DISTINCT FROM NEW.home_node THEN
                    RAISE EXCEPTION 'El nodo de pertenencia de la cuenta es inmutable.' USING ERRCODE = '23514';
                  END IF;
                  RETURN NEW;
                END $$;
                CREATE TRIGGER trg_customer_accounts_nodo_inmutable BEFORE UPDATE ON crm.customer_accounts
                  FOR EACH ROW EXECUTE FUNCTION crm.proteger_nodo_de_cuenta();
                """);

            migrationBuilder.AddCheckConstraint(
                name: "ck_customer_accounts_home_node_no_vacio",
                schema: "crm",
                table: "customer_accounts",
                sql: "btrim(home_node) <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $guarda$ BEGIN
                  IF EXISTS (SELECT 1 FROM crm.customer_accounts) THEN
                    RAISE EXCEPTION 'No se retira el nodo de pertenencia mientras existan cuentas de cliente.' USING ERRCODE = '55000';
                  END IF;
                END $guarda$;
                DROP TRIGGER trg_customer_accounts_nodo_inmutable ON crm.customer_accounts;
                DROP FUNCTION crm.proteger_nodo_de_cuenta();
                """);
            migrationBuilder.DropCheckConstraint(
                name: "ck_customer_accounts_home_node_no_vacio",
                schema: "crm",
                table: "customer_accounts");

            migrationBuilder.DropColumn(
                name: "home_node",
                schema: "crm",
                table: "customer_accounts");
        }
    }
}
