using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CoordinatesMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartLocation_Coordinate",
                table: "Requests",
                newName: "StartCoordinate");

            migrationBuilder.RenameColumn(
                name: "EndLocation_Coordinate",
                table: "Requests",
                newName: "EndCoordinate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartCoordinate",
                table: "Requests",
                newName: "StartLocation_Coordinate");

            migrationBuilder.RenameColumn(
                name: "EndCoordinate",
                table: "Requests",
                newName: "EndLocation_Coordinate");
        }
    }
}
