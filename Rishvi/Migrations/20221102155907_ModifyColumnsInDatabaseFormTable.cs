using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ModifyColumnsInDatabaseFormTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_AccentsId",
                table: "DatabaseForm");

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
                name: "IX_DatabaseForm_AccentsId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_FitId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_NecklineId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_PatternId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "AccentsId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "FitId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "NecklineId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "PatternId",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<string>(
                name: "AccentsIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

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

            migrationBuilder.AddColumn<string>(
                name: "PatternIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccentsIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "FitIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "NecklineIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "PatternIds",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<Guid>(
                name: "AccentsId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FitId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "NecklineId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PatternId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_AccentsId",
                table: "DatabaseForm",
                column: "AccentsId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FitId",
                table: "DatabaseForm",
                column: "FitId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_NecklineId",
                table: "DatabaseForm",
                column: "NecklineId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_PatternId",
                table: "DatabaseForm",
                column: "PatternId");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_AccentsId",
                table: "DatabaseForm",
                column: "AccentsId",
                principalTable: "LookUp",
                principalColumn: "Id");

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
    }
}
