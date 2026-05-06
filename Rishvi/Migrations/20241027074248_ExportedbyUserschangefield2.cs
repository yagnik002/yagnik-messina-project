using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExportedbyUserschangefield2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StudioId",
                table: "ExportedbyUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ExportedbyUsers_StudioId",
                table: "ExportedbyUsers",
                column: "StudioId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExportedbyUsers_LookUp_StudioId",
                table: "ExportedbyUsers",
                column: "StudioId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExportedbyUsers_LookUp_StudioId",
                table: "ExportedbyUsers");

            migrationBuilder.DropIndex(
                name: "IX_ExportedbyUsers_StudioId",
                table: "ExportedbyUsers");

            migrationBuilder.DropColumn(
                name: "StudioId",
                table: "ExportedbyUsers");
        }
    }
}
