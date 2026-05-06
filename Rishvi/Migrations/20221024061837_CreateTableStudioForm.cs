using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreateTableStudioForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudioForm",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    StudioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConsignmentId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UPC = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ConditionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConditionComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudioForm", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudioForm_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioForm_AdminUser_UserId",
                        column: x => x.UserId,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioForm_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioForm_LookUp_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioForm_LookUp_StudioId",
                        column: x => x.StudioId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "StudioFormCategoryOptionDetail",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    StudioFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryOptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CategoryOptionValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudioFormCategoryOptionDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudioFormCategoryOptionDetail_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioFormCategoryOptionDetail_CategoryOption_CategoryOptionId",
                        column: x => x.CategoryOptionId,
                        principalTable: "CategoryOption",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_StudioFormCategoryOptionDetail_StudioForm_StudioFormId",
                        column: x => x.StudioFormId,
                        principalTable: "StudioForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_CategoryId",
                table: "StudioForm",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_ConditionId",
                table: "StudioForm",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_CreatedById",
                table: "StudioForm",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_StudioId",
                table: "StudioForm",
                column: "StudioId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_UserId",
                table: "StudioForm",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormCategoryOptionDetail_CategoryOptionId",
                table: "StudioFormCategoryOptionDetail",
                column: "CategoryOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormCategoryOptionDetail_CreatedById",
                table: "StudioFormCategoryOptionDetail",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormCategoryOptionDetail_StudioFormId",
                table: "StudioFormCategoryOptionDetail",
                column: "StudioFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudioFormCategoryOptionDetail");

            migrationBuilder.DropTable(
                name: "StudioForm");
        }
    }
}
