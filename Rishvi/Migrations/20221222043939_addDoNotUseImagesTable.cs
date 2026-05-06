using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class addDoNotUseImagesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DatabaseFormDoNotUseImages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DatabaseFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FolderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DatabaseFormDoNotUseImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DatabaseFormDoNotUseImages_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DatabaseFormDoNotUseImages_DatabaseForm_DatabaseFormId",
                        column: x => x.DatabaseFormId,
                        principalTable: "DatabaseForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormDoNotUseImages_CreatedById",
                table: "DatabaseFormDoNotUseImages",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseFormDoNotUseImages_DatabaseFormId",
                table: "DatabaseFormDoNotUseImages",
                column: "DatabaseFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DatabaseFormDoNotUseImages");
        }
    }
}
