using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileAndProPlayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlayerMatchHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MatchId = table.Column<int>(type: "int", nullable: true),
                    TeamIdAtMatchTime = table.Column<int>(type: "int", nullable: true),
                    OpponentPlayerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    OpponentTeamId = table.Column<int>(type: "int", nullable: true),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false),
                    Score = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerMatchHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerMatchHistories_AspNetUsers_OpponentPlayerId",
                        column: x => x.OpponentPlayerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerMatchHistories_AspNetUsers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlayerMatchHistories_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PlayerMatchHistories_Teams_OpponentTeamId",
                        column: x => x.OpponentTeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerMatchHistories_Teams_TeamIdAtMatchTime",
                        column: x => x.TeamIdAtMatchTime,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProPlayers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProPlayers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProPlayers_ProTeams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "ProTeams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchHistories_MatchId",
                table: "PlayerMatchHistories",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchHistories_OpponentPlayerId",
                table: "PlayerMatchHistories",
                column: "OpponentPlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchHistories_OpponentTeamId",
                table: "PlayerMatchHistories",
                column: "OpponentTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchHistories_PlayerId",
                table: "PlayerMatchHistories",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerMatchHistories_TeamIdAtMatchTime",
                table: "PlayerMatchHistories",
                column: "TeamIdAtMatchTime");

            migrationBuilder.CreateIndex(
                name: "IX_ProPlayers_TeamId",
                table: "ProPlayers",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerMatchHistories");

            migrationBuilder.DropTable(
                name: "ProPlayers");
        }
    }
}
