using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreateTableLookUpSizeEbayCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LookUpMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookUpMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LookUpMaster_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "LookUp",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    LookUpMasterId = table.Column<int>(type: "int", nullable: false),
                    BrandName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookUp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LookUp_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_LookUp_LookUpMaster_LookUpMasterId",
                        column: x => x.LookUpMasterId,
                        principalTable: "LookUpMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "EbayCategory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    EbayCategoryName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EbayCategoryCode = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EbayCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EbayCategory_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_EbayCategory_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Size",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    SizeName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SizeTitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Size", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Size_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Size_LookUp_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "LookUp",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EbayCategory_CategoryId",
                table: "EbayCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_EbayCategory_CreatedById",
                table: "EbayCategory",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LookUp_CreatedById",
                table: "LookUp",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_LookUp_LookUpMasterId",
                table: "LookUp",
                column: "LookUpMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_LookUpMaster_CreatedById",
                table: "LookUpMaster",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Size_CategoryId",
                table: "Size",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Size_CreatedById",
                table: "Size",
                column: "CreatedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EbayCategory");

            migrationBuilder.DropTable(
                name: "Size");

            migrationBuilder.DropTable(
                name: "LookUp");

            migrationBuilder.DropTable(
                name: "LookUpMaster");
        }
    }
}
