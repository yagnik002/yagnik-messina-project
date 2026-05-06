using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ReviewReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BrandReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FabricTypeReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GenderReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ImageReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ModelReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OtherReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SizeReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TypeReviewError",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "FabricTypeReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "GenderReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ImageReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ModelReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "OtherReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "SizeReviewError",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "TypeReviewError",
                table: "DatabaseForm");
        }
    }
}
