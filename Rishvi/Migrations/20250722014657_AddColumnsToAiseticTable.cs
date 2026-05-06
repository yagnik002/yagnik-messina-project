using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsToAiseticTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PriortyQueue",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProcessedResponse",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Request",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Response",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriortyQueue",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ProcessedResponse",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "Request",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "Response",
                table: "AisteticData");
        }
    }
}
