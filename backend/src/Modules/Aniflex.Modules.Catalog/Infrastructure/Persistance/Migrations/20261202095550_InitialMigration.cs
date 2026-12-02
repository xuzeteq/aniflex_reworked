using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Aniflex.Modules.Catalog.Infrastructure.Persistance.Migrations;

/// <inheritdoc />
public partial class _20261202095550_InitialMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.CreateTable(
            name: "animes",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "text", nullable: false),
                original_title = table.Column<string>(type: "text", nullable: false),
                poster_url = table.Column<string>(type: "text", nullable: false),
                description = table.Column<string>(type: "text", nullable: false),
                studio = table.Column<string>(type: "text", nullable: false),
                author = table.Column<string>(type: "text", nullable: false),
                release_year = table.Column<int>(type: "integer", nullable: false),
                episodes = table.Column<int>(type: "integer", nullable: false),
                total_episodes = table.Column<int>(type: "integer", nullable: true),
                rating = table.Column<decimal>(type: "numeric", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_animes", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_animes_original_title",
            schema: "catalog",
            table: "animes",
            column: "original_title");

        migrationBuilder.CreateIndex(
            name: "IX_animes_title",
            schema: "catalog",
            table: "animes",
            column: "title");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "animes",
            schema: "catalog");
    }
}
