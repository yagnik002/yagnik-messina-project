using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreateTableFeatureTypeFabricFitsTypeItemType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FabricsFitsType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EbayCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FabricsFitsName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FabricsFitsType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FabricsFitsType_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FabricsFitsType_EbayCategory_EbayCategoryId",
                        column: x => x.EbayCategoryId,
                        principalTable: "EbayCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FabricsFitsType_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeaturesType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EbayCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeatureName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeaturesType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeaturesType_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeaturesType_EbayCategory_EbayCategoryId",
                        column: x => x.EbayCategoryId,
                        principalTable: "EbayCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeaturesType_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EbayCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemType_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemType_EbayCategory_EbayCategoryId",
                        column: x => x.EbayCategoryId,
                        principalTable: "EbayCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ItemType_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FabricsFitsType_CategoryId",
                table: "FabricsFitsType",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FabricsFitsType_CreatedById",
                table: "FabricsFitsType",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FabricsFitsType_EbayCategoryId",
                table: "FabricsFitsType",
                column: "EbayCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesType_CategoryId",
                table: "FeaturesType",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesType_CreatedById",
                table: "FeaturesType",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesType_EbayCategoryId",
                table: "FeaturesType",
                column: "EbayCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_CategoryId",
                table: "ItemType",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_CreatedById",
                table: "ItemType",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_EbayCategoryId",
                table: "ItemType",
                column: "EbayCategoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FabricsFitsType");

            migrationBuilder.DropTable(
                name: "FeaturesType");

            migrationBuilder.DropTable(
                name: "ItemType");
        }
    }
}
