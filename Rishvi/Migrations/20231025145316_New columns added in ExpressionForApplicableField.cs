using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class NewcolumnsaddedinExpressionForApplicableField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdColumnName",
                table: "ExpressionForApplicableField",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LookupMasterId",
                table: "ExpressionForApplicableField",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameColumnName",
                table: "ExpressionForApplicableField",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionForApplicableField_LookupMasterId",
                table: "ExpressionForApplicableField",
                column: "LookupMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExpressionForApplicableField_LookUpMaster_LookupMasterId",
                table: "ExpressionForApplicableField",
                column: "LookupMasterId",
                principalTable: "LookUpMaster",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExpressionForApplicableField_LookUpMaster_LookupMasterId",
                table: "ExpressionForApplicableField");

            migrationBuilder.DropIndex(
                name: "IX_ExpressionForApplicableField_LookupMasterId",
                table: "ExpressionForApplicableField");

            migrationBuilder.DropColumn(
                name: "IdColumnName",
                table: "ExpressionForApplicableField");

            migrationBuilder.DropColumn(
                name: "LookupMasterId",
                table: "ExpressionForApplicableField");

            migrationBuilder.DropColumn(
                name: "NameColumnName",
                table: "ExpressionForApplicableField");
        }
    }
}
