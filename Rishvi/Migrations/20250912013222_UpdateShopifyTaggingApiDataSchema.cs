using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateShopifyTaggingApiDataSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApiRequest",
                table: "ShopifyTaggingApiData");

            migrationBuilder.RenameColumn(
                name: "ProductCount",
                table: "ShopifyTaggingApiData",
                newName: "TotalProductCount");

            migrationBuilder.RenameColumn(
                name: "ApiResponse",
                table: "ShopifyTaggingApiData",
                newName: "TaggedProductFilePath");

            migrationBuilder.AddColumn<int>(
                name: "TaggedProductCount",
                table: "ShopifyTaggingApiData",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaggedProductCount",
                table: "ShopifyTaggingApiData");

            migrationBuilder.RenameColumn(
                name: "TotalProductCount",
                table: "ShopifyTaggingApiData",
                newName: "ProductCount");

            migrationBuilder.RenameColumn(
                name: "TaggedProductFilePath",
                table: "ShopifyTaggingApiData",
                newName: "ApiResponse");

            migrationBuilder.AddColumn<string>(
                name: "ApiRequest",
                table: "ShopifyTaggingApiData",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
