using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OneToManyCarMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_CarModelId",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CarModelId",
                table: "Users",
                column: "CarModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_CarModelId",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CarModelId",
                table: "Users",
                column: "CarModelId",
                unique: true,
                filter: "[CarModelId] IS NOT NULL");
        }
    }
}
