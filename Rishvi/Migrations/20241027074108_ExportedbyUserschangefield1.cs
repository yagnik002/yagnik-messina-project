using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExportedbyUserschangefield1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExportedbyUsers_StudioForm_StudioFormId",
                table: "ExportedbyUsers");

            migrationBuilder.DropIndex(
                name: "IX_ExportedbyUsers_StudioFormId",
                table: "ExportedbyUsers");

            migrationBuilder.DropColumn(
                name: "StudioFormId",
                table: "ExportedbyUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StudioFormId",
                table: "ExportedbyUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ExportedbyUsers_StudioFormId",
                table: "ExportedbyUsers",
                column: "StudioFormId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExportedbyUsers_StudioForm_StudioFormId",
                table: "ExportedbyUsers",
                column: "StudioFormId",
                principalTable: "StudioForm",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
