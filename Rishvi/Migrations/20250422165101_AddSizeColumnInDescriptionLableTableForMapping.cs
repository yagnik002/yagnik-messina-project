using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddSizeColumnInDescriptionLableTableForMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SizeId",
                table: "DescriptionLabel",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DescriptionLabel_SizeId",
                table: "DescriptionLabel",
                column: "SizeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescriptionLabel_Size_SizeId",
                table: "DescriptionLabel",
                column: "SizeId",
                principalTable: "Size",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescriptionLabel_Size_SizeId",
                table: "DescriptionLabel");

            migrationBuilder.DropIndex(
                name: "IX_DescriptionLabel_SizeId",
                table: "DescriptionLabel");

            migrationBuilder.DropColumn(
                name: "SizeId",
                table: "DescriptionLabel");
        }
    }
}
