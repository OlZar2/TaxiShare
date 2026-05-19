using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RatingMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DriverRatingCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DriverRatingSum",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PassengerRatingCount",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PassengerRatingSum",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DriverRating",
                table: "RequestParticipants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "RequestParticipants",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DriverRatingCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DriverRatingSum",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PassengerRatingCount",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PassengerRatingSum",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DriverRating",
                table: "RequestParticipants");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "RequestParticipants");
        }
    }
}
