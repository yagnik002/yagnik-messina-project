using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ModifyColumnDatabaseformtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_Size_SizeId",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "DatabaseFormImages",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "SizeId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_Size_SizeId",
                table: "DatabaseForm",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_Size_SizeId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "DatabaseFormImages");

            migrationBuilder.AlterColumn<Guid>(
                name: "SizeId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_Size_SizeId",
                table: "DatabaseForm",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
