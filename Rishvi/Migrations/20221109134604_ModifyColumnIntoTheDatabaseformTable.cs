using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ModifyColumnIntoTheDatabaseformTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_FeaturesId",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_OtherMaterialId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "FitIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "NecklineIds",
                table: "DatabaseForm");

            migrationBuilder.RenameColumn(
                name: "PatternIds",
                table: "DatabaseForm",
                newName: "FeaturesIds");

            migrationBuilder.RenameColumn(
                name: "OtherMaterialId",
                table: "DatabaseForm",
                newName: "PatternId");

            migrationBuilder.RenameColumn(
                name: "FeaturesId",
                table: "DatabaseForm",
                newName: "NecklineId");

            migrationBuilder.RenameIndex(
                name: "IX_DatabaseForm_OtherMaterialId",
                table: "DatabaseForm",
                newName: "IX_DatabaseForm_PatternId");

            migrationBuilder.RenameIndex(
                name: "IX_DatabaseForm_FeaturesId",
                table: "DatabaseForm",
                newName: "IX_DatabaseForm_NecklineId");

            migrationBuilder.AddColumn<Guid>(
                name: "FitId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherMaterial",
                table: "DatabaseForm",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FitId",
                table: "DatabaseForm",
                column: "FitId");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_FitId",
                table: "DatabaseForm",
                column: "FitId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_NecklineId",
                table: "DatabaseForm",
                column: "NecklineId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_PatternId",
                table: "DatabaseForm",
                column: "PatternId",
                principalTable: "LookUp",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_FitId",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_NecklineId",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_PatternId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_FitId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "FitId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "OtherMaterial",
                table: "DatabaseForm");

            migrationBuilder.RenameColumn(
                name: "PatternId",
                table: "DatabaseForm",
                newName: "OtherMaterialId");

            migrationBuilder.RenameColumn(
                name: "NecklineId",
                table: "DatabaseForm",
                newName: "FeaturesId");

            migrationBuilder.RenameColumn(
                name: "FeaturesIds",
                table: "DatabaseForm",
                newName: "PatternIds");

            migrationBuilder.RenameIndex(
                name: "IX_DatabaseForm_PatternId",
                table: "DatabaseForm",
                newName: "IX_DatabaseForm_OtherMaterialId");

            migrationBuilder.RenameIndex(
                name: "IX_DatabaseForm_NecklineId",
                table: "DatabaseForm",
                newName: "IX_DatabaseForm_FeaturesId");

            migrationBuilder.AddColumn<string>(
                name: "FitIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NecklineIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_FeaturesId",
                table: "DatabaseForm",
                column: "FeaturesId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_OtherMaterialId",
                table: "DatabaseForm",
                column: "OtherMaterialId",
                principalTable: "LookUp",
                principalColumn: "Id");
        }
    }
}
