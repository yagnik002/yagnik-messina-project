using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreateDatabaseFormTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UPC",
                table: "StudioForm",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 5000,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFetchedInDatabaseForm",
                table: "StudioForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DatabaseForm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    StudioFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DatabaseFormTitle = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    BrandId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EbayCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SizeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SizeTitle = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DescriptionLabel = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LabelSizeDifferFromMeasurmentAndFit = table.Column<bool>(type: "bit", nullable: false),
                    ConditionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AdditionalConditionRemark = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FeaturesTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FabricsFitsTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ItemTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StyleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FeaturesId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AccentsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ColourId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PatternId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClouserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OtherMaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FabricTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NecklineId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SleeveLengthId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConsignmentId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UPC = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Vintage = table.Column<bool>(type: "bit", nullable: false),
                    IsImportToLinnworks = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatabaseForm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DatabaseForm_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DatabaseForm_AdminUser_UserId",
                        column: x => x.UserId,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_EbayCategory_EbayCategoryId",
                        column: x => x.EbayCategoryId,
                        principalTable: "EbayCategory",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_FabricsFitsType_FabricsFitsTypeId",
                        column: x => x.FabricsFitsTypeId,
                        principalTable: "FabricsFitsType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_FeaturesType_FeaturesTypeId",
                        column: x => x.FeaturesTypeId,
                        principalTable: "FeaturesType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_ItemType_ItemTypeId",
                        column: x => x.ItemTypeId,
                        principalTable: "ItemType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_AccentsId",
                        column: x => x.AccentsId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_BrandId",
                        column: x => x.BrandId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_ClouserId",
                        column: x => x.ClouserId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_ColourId",
                        column: x => x.ColourId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_FabricTypeId",
                        column: x => x.FabricTypeId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_FeaturesId",
                        column: x => x.FeaturesId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_FitId",
                        column: x => x.FitId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_ModelId",
                        column: x => x.ModelId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_NecklineId",
                        column: x => x.NecklineId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_OtherMaterialId",
                        column: x => x.OtherMaterialId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_PatternId",
                        column: x => x.PatternId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_SleeveLengthId",
                        column: x => x.SleeveLengthId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_LookUp_StyleId",
                        column: x => x.StyleId,
                        principalTable: "LookUp",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DatabaseForm_Size_SizeId",
                        column: x => x.SizeId,
                        principalTable: "Size",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DatabaseForm_StudioForm_StudioFormId",
                        column: x => x.StudioFormId,
                        principalTable: "StudioForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DatabaseFormCategoryOptionDetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DatabaseFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryOptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryOptionValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatabaseFormCategoryOptionDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DatabaseFormCategoryOptionDetail_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DatabaseFormCategoryOptionDetail_CategoryOption_CategoryOptionId",
                        column: x => x.CategoryOptionId,
                        principalTable: "CategoryOption",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DatabaseFormCategoryOptionDetail_DatabaseForm_DatabaseFormId",
                        column: x => x.DatabaseFormId,
                        principalTable: "DatabaseForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "DatabaseFormImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DatabaseFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DatabaseFormImagesType = table.Column<int>(type: "int", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatabaseFormImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DatabaseFormImages_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_DatabaseFormImages_DatabaseForm_DatabaseFormId",
                        column: x => x.DatabaseFormId,
                        principalTable: "DatabaseForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_AccentsId",
                table: "DatabaseForm",
                column: "AccentsId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_BrandId",
                table: "DatabaseForm",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_CategoryId",
                table: "DatabaseForm",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ClouserId",
                table: "DatabaseForm",
                column: "ClouserId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ColourId",
                table: "DatabaseForm",
                column: "ColourId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ConditionId",
                table: "DatabaseForm",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_CreatedById",
                table: "DatabaseForm",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_EbayCategoryId",
                table: "DatabaseForm",
                column: "EbayCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FabricsFitsTypeId",
                table: "DatabaseForm",
                column: "FabricsFitsTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FabricTypeId",
                table: "DatabaseForm",
                column: "FabricTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FeaturesId",
                table: "DatabaseForm",
                column: "FeaturesId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FeaturesTypeId",
                table: "DatabaseForm",
                column: "FeaturesTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_FitId",
                table: "DatabaseForm",
                column: "FitId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ItemTypeId",
                table: "DatabaseForm",
                column: "ItemTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_MaterialId",
                table: "DatabaseForm",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ModelId",
                table: "DatabaseForm",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_NecklineId",
                table: "DatabaseForm",
                column: "NecklineId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_OtherMaterialId",
                table: "DatabaseForm",
                column: "OtherMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_PatternId",
                table: "DatabaseForm",
                column: "PatternId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_SizeId",
                table: "DatabaseForm",
                column: "SizeId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_SleeveLengthId",
                table: "DatabaseForm",
                column: "SleeveLengthId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_StudioFormId",
                table: "DatabaseForm",
                column: "StudioFormId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_StyleId",
                table: "DatabaseForm",
                column: "StyleId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_UserId",
                table: "DatabaseForm",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormCategoryOptionDetail_CategoryOptionId",
                table: "DatabaseFormCategoryOptionDetail",
                column: "CategoryOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormCategoryOptionDetail_CreatedById",
                table: "DatabaseFormCategoryOptionDetail",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormCategoryOptionDetail_DatabaseFormId",
                table: "DatabaseFormCategoryOptionDetail",
                column: "DatabaseFormId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormImages_CreatedById",
                table: "DatabaseFormImages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormImages_DatabaseFormId",
                table: "DatabaseFormImages",
                column: "DatabaseFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatabaseFormCategoryOptionDetail");

            migrationBuilder.DropTable(
                name: "DatabaseFormImages");

            migrationBuilder.DropTable(
                name: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsFetchedInDatabaseForm",
                table: "StudioForm");

            migrationBuilder.AlterColumn<string>(
                name: "UPC",
                table: "StudioForm",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
