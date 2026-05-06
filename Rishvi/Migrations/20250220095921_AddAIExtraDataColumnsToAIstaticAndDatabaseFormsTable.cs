using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddAIExtraDataColumnsToAIstaticAndDatabaseFormsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiCondition",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiCountryOfManufacture",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiDescription",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiExactMaterialComposition",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AiWashingInstructions",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Condition",
                table: "AisteticData",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfManufacture",
                table: "AisteticData",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExactMaterialComposition",
                table: "AisteticData",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WashingInstructions",
                table: "AisteticData",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiCondition",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "AiCountryOfManufacture",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "AiDescription",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "AiExactMaterialComposition",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "AiWashingInstructions",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "CountryOfManufacture",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ExactMaterialComposition",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "WashingInstructions",
                table: "AisteticData");
        }
    }
}
