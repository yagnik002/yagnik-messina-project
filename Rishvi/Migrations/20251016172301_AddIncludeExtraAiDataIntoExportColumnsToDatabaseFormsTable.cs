using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddIncludeExtraAiDataIntoExportColumnsToDatabaseFormsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiConditionInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiCountryOfManufactureInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiDefectsInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiDescriptionInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiExactMaterialCompositionInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IncludeAiWashingInstructionsInExport",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IncludeAiConditionInExport",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IncludeAiCountryOfManufactureInExport",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IncludeAiDefectsInExport",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IncludeAiDescriptionInExport",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IncludeAiExactMaterialCompositionInExport",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IncludeAiWashingInstructionsInExport",
                table: "DatabaseForm");
        }
    }
}
