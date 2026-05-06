using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ShopifyAndEbayListingCreateTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEbayCreateTemplate",
                table: "ShopifyAndEbayListing",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsShopifyCreateTemplate",
                table: "ShopifyAndEbayListing",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEbayCreateTemplate",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "IsShopifyCreateTemplate",
                table: "ShopifyAndEbayListing");
        }
    }
}
