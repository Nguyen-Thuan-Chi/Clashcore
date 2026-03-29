using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRiotStatsAndLolCache : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LolStatsLastUpdated",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiotGameName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RiotTagLine",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LolMatchCaches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MatchId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChampionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Win = table.Column<bool>(type: "bit", nullable: false),
                    Kills = table.Column<int>(type: "int", nullable: false),
                    Deaths = table.Column<int>(type: "int", nullable: false),
                    Assists = table.Column<int>(type: "int", nullable: false),
                    CS = table.Column<int>(type: "int", nullable: false),
                    CSPerMin = table.Column<double>(type: "float", nullable: false),
                    GameMode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GameDurationSeconds = table.Column<int>(type: "int", nullable: false),
                    GameEndTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CachedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LolMatchCaches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LolMatchCaches_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LolMatchCaches_UserId_MatchId",
                table: "LolMatchCaches",
                columns: new[] { "UserId", "MatchId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LolMatchCaches");

            migrationBuilder.DropColumn(
                name: "LolStatsLastUpdated",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RiotGameName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RiotTagLine",
                table: "AspNetUsers");
        }
    }
}
