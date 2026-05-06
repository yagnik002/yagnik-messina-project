using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddConfidenceAndAlternativesColumnsAisteticTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccentsConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BrandConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureAlternatives",
                table: "AisteticData",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColourAlternatives",
                table: "AisteticData",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColourConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EbayCategoryConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FabricTypeAlternatives",
                table: "AisteticData",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FabricTypeConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeaturesConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FitAlternatives",
                table: "AisteticData",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FitConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemTypeAlternatives",
                table: "AisteticData",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemTypeConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaterialConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NecklineConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PatternConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SleeveLengthConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StyleConfidence",
                table: "AisteticData",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccentsConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "BrandConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "CategoryConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ClosureAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ClosureConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ColourAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ColourConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "EbayCategoryConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FabricTypeAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FabricTypeConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FeaturesConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FitAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FitConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "GenderConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ItemTypeAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ItemTypeConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "MaterialConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ModelConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "NecklineConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "PatternConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "SleeveLengthConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "StyleConfidence",
                table: "AisteticData");
        }
    }
}
