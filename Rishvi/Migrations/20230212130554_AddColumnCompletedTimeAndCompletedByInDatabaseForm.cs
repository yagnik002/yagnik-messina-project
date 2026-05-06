using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddColumnCompletedTimeAndCompletedByInDatabaseForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompletedById",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedTime",
                table: "DatabaseForm",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_CompletedById",
                table: "DatabaseForm",
                column: "CompletedById");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_AdminUser_CompletedById",
                table: "DatabaseForm",
                column: "CompletedById",
                principalTable: "AdminUser",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_AdminUser_CompletedById",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_CompletedById",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "CompletedById",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "CompletedTime",
                table: "DatabaseForm");
        }
    }
}
