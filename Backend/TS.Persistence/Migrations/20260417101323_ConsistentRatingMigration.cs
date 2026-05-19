using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConsistentRatingMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsConsistent",
                table: "ParticipantToParticipantRequestRates",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsConsistent",
                table: "ParticipantToParticipantRequestRates");
        }
    }
}
