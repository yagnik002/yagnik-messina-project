using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ShopifyAndEbayListingfordateupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ShopifyAndEbayListing");

            migrationBuilder.AddColumn<DateTime>(
                name: "EbayCreatedAt",
                table: "ShopifyAndEbayListing",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShopifyCreatedAt",
                table: "ShopifyAndEbayListing",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EbayCreatedAt",
                table: "ShopifyAndEbayListing");

            migrationBuilder.DropColumn(
                name: "ShopifyCreatedAt",
                table: "ShopifyAndEbayListing");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ShopifyAndEbayListing",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GetDate()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "ShopifyAndEbayListing",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GetDate()");
        }
    }
}
