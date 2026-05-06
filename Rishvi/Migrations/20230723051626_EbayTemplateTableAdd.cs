using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class EbayTemplateTableAdd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EbayTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    IsCreatedWithMappingTool = table.Column<bool>(type: "bit", nullable: false),
                    TemplateId = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    InventoryItemId = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ConfigId = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ConfigName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ListingIds = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    StartPrice = table.Column<double>(type: "float", nullable: false),
                    ReservePrice = table.Column<double>(type: "float", nullable: false),
                    BINPrice = table.Column<double>(type: "float", nullable: false),
                    AutoAccept = table.Column<double>(type: "float", nullable: false),
                    AutoDecline = table.Column<double>(type: "float", nullable: false),
                    OriginalRetailPrice = table.Column<double>(type: "float", nullable: false),
                    AvailableQuantity = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    IsCatalogMatch = table.Column<bool>(type: "bit", nullable: false),
                    DontUseVariationPictures = table.Column<bool>(type: "bit", nullable: false),
                    IsProductConfirmationRequired = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ePID = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    Adjustments = table.Column<int>(type: "int", nullable: false),
                    IsPendingRelist = table.Column<bool>(type: "bit", nullable: false),
                    IsReadOnly = table.Column<bool>(type: "bit", nullable: false),
                    IsVirtualTemplate = table.Column<bool>(type: "bit", nullable: false),
                    UseSuggestedCategory = table.Column<bool>(type: "bit", nullable: false),
                    AllowCategoryChange = table.Column<bool>(type: "bit", nullable: false),
                    IsRecommendation = table.Column<bool>(type: "bit", nullable: false),
                    UseNewApi = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EbayTemplates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EbayTemplates");
        }
    }
}
