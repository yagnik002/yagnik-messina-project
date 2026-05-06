using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddShoeShaftStyleAndToeShapeColumnsWithLookupReference : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ShoeShaftStyleId",
                table: "DatabaseForm",
                column: "ShoeShaftStyleId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ToeShapeId",
                table: "DatabaseForm",
                column: "ToeShapeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_ShoeShaftStyleId",
                table: "DatabaseForm",
                column: "ShoeShaftStyleId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_ToeShapeId",
                table: "DatabaseForm",
                column: "ToeShapeId",
                principalTable: "LookUp",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_ShoeShaftStyleId",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_ToeShapeId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_ShoeShaftStyleId",
                table: "DatabaseForm");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_ToeShapeId",
                table: "DatabaseForm");
        }
    }
}
