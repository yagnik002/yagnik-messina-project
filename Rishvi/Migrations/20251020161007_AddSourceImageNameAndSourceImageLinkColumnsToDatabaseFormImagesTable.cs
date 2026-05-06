using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddSourceImageNameAndSourceImageLinkColumnsToDatabaseFormImagesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SourceImageLink",
                table: "DatabaseFormImages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceImageName",
                table: "DatabaseFormImages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourceImageLink",
                table: "DatabaseFormImages");

            migrationBuilder.DropColumn(
                name: "SourceImageName",
                table: "DatabaseFormImages");
        }
    }
}
