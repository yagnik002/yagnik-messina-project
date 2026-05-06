using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class removesize : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_Size_SizeId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_SizeId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "LabelSizeDifferFromMeasurmentAndFit",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SizeId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SizeTitle",
                table: "StudioForm");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "LabelSizeDifferFromMeasurmentAndFit",
                table: "StudioForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SizeId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SizeTitle",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_SizeId",
                table: "StudioForm",
                column: "SizeId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_Size_SizeId",
                table: "StudioForm",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "Id");
        }
    }
}
