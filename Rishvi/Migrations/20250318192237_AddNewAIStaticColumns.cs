using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddNewAIStaticColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccentsIdsAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFabricsFitsTypeIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeaturesIdsAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeaturesTypeIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Accent",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Defects",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FabricFitAlternatives",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FabricFitConfidence",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FabricFitType",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureType",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureTypeAlternatives",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeatureTypeConfidence",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LabelSize",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ListingTitle",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecommendPrice",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAccentsIdsAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFabricsFitsTypeIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFeaturesIdsAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFeaturesTypeIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "Accent",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "Defects",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FabricFitAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FabricFitConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FabricFitType",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FeatureType",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FeatureTypeAlternatives",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "FeatureTypeConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "LabelSize",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ListingTitle",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "RecommendPrice",
                table: "AisteticData");
        }
    }
}
