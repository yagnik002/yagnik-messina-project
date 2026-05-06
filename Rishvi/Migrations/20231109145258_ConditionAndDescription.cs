using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ConditionAndDescription : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ConditionCommentId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DescriptionLabelId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_ConditionCommentId",
                table: "StudioForm",
                column: "ConditionCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_DescriptionLabelId",
                table: "StudioForm",
                column: "DescriptionLabelId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_ConditionComment_ConditionCommentId",
                table: "StudioForm",
                column: "ConditionCommentId",
                principalTable: "ConditionComment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_DescriptionLabel_DescriptionLabelId",
                table: "StudioForm",
                column: "DescriptionLabelId",
                principalTable: "DescriptionLabel",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_ConditionComment_ConditionCommentId",
                table: "StudioForm");

            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_DescriptionLabel_DescriptionLabelId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_ConditionCommentId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_DescriptionLabelId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "ConditionCommentId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "DescriptionLabelId",
                table: "StudioForm");
        }
    }
}
