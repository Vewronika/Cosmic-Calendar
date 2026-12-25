using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AstroPlanner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSpaceObjectConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SpaceObjects",
                keyColumn: "SpaceObjectId",
                keyValue: 1m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "SpaceObjects",
                columns: new[] { "SpaceObjectId", "Declination", "Diameter", "Magnitude", "Mass", "ObjectType", "RightAscension", "SpaceObjectName" },
                values: new object[] { 1m, null, 3474.8000000000002, -12.74, 0.073419999999999999, 1, null, "The Moon" });
        }
    }
}
