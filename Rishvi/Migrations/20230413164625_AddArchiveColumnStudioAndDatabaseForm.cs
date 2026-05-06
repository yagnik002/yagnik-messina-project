using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddArchiveColumnStudioAndDatabaseForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchiveDate",
                table: "StudioForm",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchive",
                table: "StudioForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchiveDate",
                table: "DatabaseForm",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchive",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchiveDate",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "IsArchive",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "ArchiveDate",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsArchive",
                table: "DatabaseForm");
        }
    }
}
