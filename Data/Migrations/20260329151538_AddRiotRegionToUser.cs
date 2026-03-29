using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRiotRegionToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RiotRegion",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiotRegion",
                table: "AspNetUsers");
        }
    }
}
