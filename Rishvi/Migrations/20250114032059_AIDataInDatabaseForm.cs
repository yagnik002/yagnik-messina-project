using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AIDataInDatabaseForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAIData",
                table: "DatabaseFormCategoryOptionDetail",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsBrandIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCategoryIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsClourserIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsColourIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEbayCategoryIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFabricTypeIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFitIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsGenderIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsItemTypeIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMaterialIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsModelIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsNecklineIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPatternIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSleeveLengthIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStyleIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAIData",
                table: "DatabaseFormCategoryOptionDetail");

            migrationBuilder.DropColumn(
                name: "IsBrandIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsCategoryIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsClourserIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsColourIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsEbayCategoryIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFabricTypeIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFitIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsGenderIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsItemTypeIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsMaterialIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsModelIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsNecklineIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsPatternIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsSleeveLengthIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsStyleIdAIData",
                table: "DatabaseForm");
        }
    }
}
