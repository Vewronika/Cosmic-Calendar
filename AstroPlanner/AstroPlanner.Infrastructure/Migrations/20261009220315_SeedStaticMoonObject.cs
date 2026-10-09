using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AstroPlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedStaticMoonObject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SpaceObjects",
                columns: new[] { "SpaceObjectId", "Declination", "Diameter", "Magnitude", "Mass", "ObjectType", "RightAscension", "SpaceObjectName" },
                values: new object[] { 1m, null, 3474.8000000000002, -12.74, 7.3419999999999996, 1, null, "The Moon" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SpaceObjects",
                keyColumn: "SpaceObjectId",
                keyValue: 1m);
        }
    }
}
