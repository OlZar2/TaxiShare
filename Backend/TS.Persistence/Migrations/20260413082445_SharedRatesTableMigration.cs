using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SharedRatesTableMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverRating",
                table: "RequestParticipants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DriverRating",
                table: "RequestParticipants",
                type: "int",
                nullable: true);
        }
    }
}
