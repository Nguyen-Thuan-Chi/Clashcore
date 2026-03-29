using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clashcore.Migrations
{
    /// <inheritdoc />
    public partial class AddProMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProTeams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProTeams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProMatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamAId = table.Column<int>(type: "int", nullable: false),
                    TeamBId = table.Column<int>(type: "int", nullable: false),
                    TournamentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    MatchTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WinnerId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProMatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProMatches_ProTeams_TeamAId",
                        column: x => x.TeamAId,
                        principalTable: "ProTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProMatches_ProTeams_TeamBId",
                        column: x => x.TeamBId,
                        principalTable: "ProTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProMatches_ProTeams_WinnerId",
                        column: x => x.WinnerId,
                        principalTable: "ProTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProMatches_TeamAId",
                table: "ProMatches",
                column: "TeamAId");

            migrationBuilder.CreateIndex(
                name: "IX_ProMatches_TeamBId",
                table: "ProMatches",
                column: "TeamBId");

            migrationBuilder.CreateIndex(
                name: "IX_ProMatches_WinnerId",
                table: "ProMatches",
                column: "WinnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProMatches");

            migrationBuilder.DropTable(
                name: "ProTeams");
        }
    }
}
