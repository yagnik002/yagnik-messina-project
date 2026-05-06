using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class TiktokEbayCategoryMappingv1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TitleExclusionList",
                table: "TiktokConfiguration",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SKUExclusionList",
                table: "TiktokConfiguration",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "TiktokEbayCategoryMapping",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TiktokCategoryMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EbayCategoryMappingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiktokEbayCategoryMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiktokEbayCategoryMapping_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TiktokEbayCategoryMapping_EbayCategory_EbayCategoryMappingId",
                        column: x => x.EbayCategoryMappingId,
                        principalTable: "EbayCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TiktokEbayCategoryMapping_TiktokCategory_TiktokCategoryMappingId",
                        column: x => x.TiktokCategoryMappingId,
                        principalTable: "TiktokCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiktokEbayCategoryMapping_CreatedById",
                table: "TiktokEbayCategoryMapping",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_TiktokEbayCategoryMapping_EbayCategoryMappingId",
                table: "TiktokEbayCategoryMapping",
                column: "EbayCategoryMappingId");

            migrationBuilder.CreateIndex(
                name: "IX_TiktokEbayCategoryMapping_TiktokCategoryMappingId",
                table: "TiktokEbayCategoryMapping",
                column: "TiktokCategoryMappingId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TiktokEbayCategoryMapping");

            migrationBuilder.AlterColumn<string>(
                name: "TitleExclusionList",
                table: "TiktokConfiguration",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SKUExclusionList",
                table: "TiktokConfiguration",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldNullable: true);
        }
    }
}
