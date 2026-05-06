using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations.SqlFiles
{
    public partial class BrandandMaterial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BrandId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MaterialId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherMaterial",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SizeId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_BrandId",
                table: "StudioForm",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_MaterialId",
                table: "StudioForm",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_SizeId",
                table: "StudioForm",
                column: "SizeId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_LookUp_BrandId",
                table: "StudioForm",
                column: "BrandId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_LookUp_MaterialId",
                table: "StudioForm",
                column: "MaterialId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_Size_SizeId",
                table: "StudioForm",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_LookUp_BrandId",
                table: "StudioForm");

            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_LookUp_MaterialId",
                table: "StudioForm");

            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_Size_SizeId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_BrandId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_MaterialId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_SizeId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "MaterialId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "OtherMaterial",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SizeId",
                table: "StudioForm");
        }
    }
}
