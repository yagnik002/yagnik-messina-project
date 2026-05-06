using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class SuzeSize : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StandardDeviations",
                table: "DatabaseFormCategoryOptionDetail",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SizeStandardDeviations",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StandardDeviations",
                table: "DatabaseFormCategoryOptionDetail");

            migrationBuilder.DropColumn(
                name: "SizeStandardDeviations",
                table: "DatabaseForm");
        }
    }
}
