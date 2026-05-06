using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSkuBinRackColumnsInStudioAndDatabaseForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SkuBinRack",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "SkuBinRackUpdatedAtUtc",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<string>(
                name: "SkuBinRack",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SkuBinRackUpdatedAtUtc",
                table: "StudioForm",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SkuBinRack",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SkuBinRackUpdatedAtUtc",
                table: "StudioForm");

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
        }
    }
}
