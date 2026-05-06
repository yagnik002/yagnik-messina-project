using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreatePriceSoldSuggestionTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PriceSoldSuggestion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EbayCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvgPriceSold = table.Column<double>(type: "float", nullable: false),
                    MinPriceSold = table.Column<double>(type: "float", nullable: false),
                    MaxPriceSold = table.Column<double>(type: "float", nullable: false),
                    Orders = table.Column<int>(type: "int", nullable: false),
                    Soldunits = table.Column<int>(type: "int", nullable: false),
                    TotalSalesValue = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceSoldSuggestion", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceSoldSuggestion");
        }
    }
}
