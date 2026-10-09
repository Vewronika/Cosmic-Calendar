using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AstroPlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedStaticMoonObject1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SpaceObjects",
                keyColumn: "SpaceObjectId",
                keyValue: 1m,
                column: "Mass",
                value: 0.073419999999999999);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SpaceObjects",
                keyColumn: "SpaceObjectId",
                keyValue: 1m,
                column: "Mass",
                value: 7.3419999999999996);
        }
    }
}
