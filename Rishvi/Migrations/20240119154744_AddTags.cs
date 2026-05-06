using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddTags : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tag",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TagsId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TagsIds",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tag",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TagsIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_TagsId",
                table: "StudioForm",
                column: "TagsId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_Tags_TagsId",
                table: "StudioForm",
                column: "TagsId",
                principalTable: "Tags",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_Tags_TagsId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_TagsId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "Tag",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "TagsId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "TagsIds",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "Tag",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "TagsIds",
                table: "DatabaseForm");
        }
    }
}
