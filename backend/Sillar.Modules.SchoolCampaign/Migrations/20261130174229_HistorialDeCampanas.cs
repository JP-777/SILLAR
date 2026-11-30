using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sillar.Modules.SchoolCampaign.Migrations
{
    /// <inheritdoc />
    public partial class HistorialDeCampanas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "season_changes",
                schema: "school_campaign",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    season_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    author_name = table.Column<string>(type: "text", nullable: false),
                    author_local_id = table.Column<int>(type: "integer", nullable: false),
                    author_home_node = table.Column<string>(type: "text", nullable: false),
                    at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    before_json = table.Column<string>(type: "jsonb", nullable: true),
                    after_json = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_season_changes", x => x.id);
                    table.CheckConstraint("ck_season_changes_author", "author_local_id > 0 AND btrim(author_name) <> '' AND btrim(author_home_node) <> ''");
                    table.ForeignKey(
                        name: "FK_season_changes_seasons_season_id",
                        column: x => x.season_id,
                        principalSchema: "school_campaign",
                        principalTable: "seasons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_season_changes_season_id_version",
                schema: "school_campaign",
                table: "season_changes",
                columns: new[] { "season_id", "version" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "season_changes",
                schema: "school_campaign");
        }
    }
}
