using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class SizeTitle : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescriptionLabel",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LabelSizeDifferFromMeasurmentAndFit",
                table: "StudioForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SizeTitle",
                table: "StudioForm",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DescriptionLabel",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "LabelSizeDifferFromMeasurmentAndFit",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "SizeTitle",
                table: "StudioForm");
        }
    }
}
