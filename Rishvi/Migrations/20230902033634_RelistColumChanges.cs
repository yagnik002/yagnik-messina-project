using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class RelistColumChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndListStatus",
                table: "EbayTemplates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRelist",
                table: "EbayTemplates",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReListAt",
                table: "EbayTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReListStatus",
                table: "EbayTemplates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndListStatus",
                table: "EbayTemplates");

            migrationBuilder.DropColumn(
                name: "IsRelist",
                table: "EbayTemplates");

            migrationBuilder.DropColumn(
                name: "ReListAt",
                table: "EbayTemplates");

            migrationBuilder.DropColumn(
                name: "ReListStatus",
                table: "EbayTemplates");
        }
    }
}
