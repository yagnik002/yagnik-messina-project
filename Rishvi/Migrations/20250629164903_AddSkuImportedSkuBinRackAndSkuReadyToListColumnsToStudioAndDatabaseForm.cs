using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddSkuImportedSkuBinRackAndSkuReadyToListColumnsToStudioAndDatabaseForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSkuImportedToLinnworks",
                table: "StudioForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SkuImportedToLinnworksAtUtc",
                table: "StudioForm",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSkuReadyToList",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SkuBinRack",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SkuBinRackUpdatedAtUtc",
                table: "DatabaseForm",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SkuReadyToListAtUtc",
                table: "DatabaseForm",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSkuImportedToLinnworks",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SkuImportedToLinnworksAtUtc",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "IsSkuReadyToList",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "SkuBinRack",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "SkuBinRackUpdatedAtUtc",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "SkuReadyToListAtUtc",
                table: "DatabaseForm");
        }
    }
}
