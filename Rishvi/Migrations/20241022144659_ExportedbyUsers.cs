using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExportedbyUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExportedbyUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudioFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExportTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExportedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExportedbyUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExportedbyUsers_AdminUser_ExportedById",
                        column: x => x.ExportedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExportedbyUsers_StudioForm_StudioFormId",
                        column: x => x.StudioFormId,
                        principalTable: "StudioForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExportedbyUsers_ExportedById",
                table: "ExportedbyUsers",
                column: "ExportedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExportedbyUsers_StudioFormId",
                table: "ExportedbyUsers",
                column: "StudioFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExportedbyUsers");
        }
    }
}
