using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ParticipantToParticipantRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rating",
                table: "RequestParticipants");

            migrationBuilder.CreateTable(
                name: "ParticipantToParticipantRequestRates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RatedParticipantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RaterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParticipantToParticipantRequestRates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParticipantToParticipantRequestRates_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ParticipantToParticipantRequestRates_RaterId_RatedParticipantId_RequestId",
                table: "ParticipantToParticipantRequestRates",
                columns: new[] { "RaterId", "RatedParticipantId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ParticipantToParticipantRequestRates_RequestId",
                table: "ParticipantToParticipantRequestRates",
                column: "RequestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ParticipantToParticipantRequestRates");

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "RequestParticipants",
                type: "int",
                nullable: true);
        }
    }
}
