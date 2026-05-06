using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddNewFieldsShopifyAndEbayListing : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEbay",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "IsShopify",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "ProcessStatus",
                table: "ShopifyAndEbayListing");

            migrationBuilder.AddColumn<string>(
                name: "EbayErrorMsg",
                table: "ShopifyAndEbayListing",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EbayStatus",
                table: "ShopifyAndEbayListing",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ShopifyErrorMsg",
                table: "ShopifyAndEbayListing",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShopifyStatus",
                table: "ShopifyAndEbayListing",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EbayErrorMsg",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "EbayStatus",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "ShopifyErrorMsg",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "ShopifyStatus",
                table: "ShopifyAndEbayListing");

            migrationBuilder.AddColumn<bool>(
                name: "IsEbay",
                table: "ShopifyAndEbayListing",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsShopify",
                table: "ShopifyAndEbayListing",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ProcessStatus",
                table: "ShopifyAndEbayListing",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
