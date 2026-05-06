using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ImaginaryImageUpdateProgress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NoOfImaginaryImageGenerated",
                table: "DatabaseForm",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfImaginaryImageSent",
                table: "DatabaseForm",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NoOfImaginaryImageGenerated",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "NoOfImaginaryImageSent",
                table: "DatabaseForm");
        }
    }
}
