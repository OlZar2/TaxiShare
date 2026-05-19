using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DriversCandidatesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDriverSearchFeatureEnabled",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "RequestDriverCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    IsChosen = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDriverCandidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestDriverCandidates_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RequestDriverCandidates_Users_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RequestDriverCandidates_DriverId",
                table: "RequestDriverCandidates",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestDriverCandidates_RequestId_DriverId",
                table: "RequestDriverCandidates",
                columns: new[] { "RequestId", "DriverId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RequestDriverCandidates");

            migrationBuilder.DropColumn(
                name: "IsDriverSearchFeatureEnabled",
                table: "Requests");
        }
    }
}
