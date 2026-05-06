using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryIdToImageProcessingSettingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                table: "ImageProcessingSettings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImageProcessingSettings_CategoryId",
                table: "ImageProcessingSettings",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ImageProcessingSettings_LookUp_CategoryId",
                table: "ImageProcessingSettings",
                column: "CategoryId",
                principalTable: "LookUp",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ImageProcessingSettings_LookUp_CategoryId",
                table: "ImageProcessingSettings");

            migrationBuilder.DropIndex(
                name: "IX_ImageProcessingSettings_CategoryId",
                table: "ImageProcessingSettings");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ImageProcessingSettings");
        }
    }
}
