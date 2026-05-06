using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddGuidanceScaleAndSafetyToleranceColumnsToImageProcessingModelsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "GuidanceScale",
                table: "ImageProcessingModels",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SafetyTolerance",
                table: "ImageProcessingModels",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuidanceScale",
                table: "ImageProcessingModels");

            migrationBuilder.DropColumn(
                name: "SafetyTolerance",
                table: "ImageProcessingModels");
        }
    }
}
