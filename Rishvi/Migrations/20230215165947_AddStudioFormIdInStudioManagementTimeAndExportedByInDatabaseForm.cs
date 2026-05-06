using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddStudioFormIdInStudioManagementTimeAndExportedByInDatabaseForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StudioId",
                table: "StudioManagementTime",
                newName: "StudioFormId");

            migrationBuilder.AddColumn<Guid>(
                name: "ExportedById",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioManagementTime_StudioFormId",
                table: "StudioManagementTime",
                column: "StudioFormId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ExportedById",
                table: "DatabaseForm",
                column: "ExportedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_AdminUser_ExportedById",
                table: "DatabaseForm",
                column: "ExportedById",
                principalTable: "AdminUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioManagementTime_StudioForm_StudioFormId",
                table: "StudioManagementTime",
                column: "StudioFormId",
                principalTable: "StudioForm",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_AdminUser_ExportedById",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_StudioManagementTime_StudioForm_StudioFormId",
                table: "StudioManagementTime");

            migrationBuilder.DropIndex(
                name: "IX_StudioManagementTime_StudioFormId",
                table: "StudioManagementTime");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_ExportedById",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ExportedById",
                table: "DatabaseForm");

            migrationBuilder.RenameColumn(
                name: "StudioFormId",
                table: "StudioManagementTime",
                newName: "StudioId");
        }
    }
}
