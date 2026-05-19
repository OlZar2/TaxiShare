using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ImageRenameMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_Images_ImageId",
                table: "Requests");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.CreateTable(
                name: "ImageLinks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageLinks", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_ImageLinks_ImageId",
                table: "Requests",
                column: "ImageId",
                principalTable: "ImageLinks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_ImageLinks_ImageId",
                table: "Requests");

            migrationBuilder.DropTable(
                name: "ImageLinks");

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_Images_ImageId",
                table: "Requests",
                column: "ImageId",
                principalTable: "Images",
                principalColumn: "Id");
        }
    }
}
