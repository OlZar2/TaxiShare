using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PublishedAtMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAt",
                table: "TaxiShareNotifications",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublishedAt",
                table: "TaxiShareNotifications");
        }
    }
}
