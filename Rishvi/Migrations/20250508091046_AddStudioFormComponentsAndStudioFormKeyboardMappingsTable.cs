using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddStudioFormComponentsAndStudioFormKeyboardMappingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudioFormComponents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    StudioFormComponentName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HtmlId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudioFormComponents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudioFormComponents_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudioFormKeyboardMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    KeyCombination = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    StudioFormComponentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudioFormKeyboardMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudioFormKeyboardMappings_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudioFormKeyboardMappings_StudioFormComponents_StudioFormComponentId",
                        column: x => x.StudioFormComponentId,
                        principalTable: "StudioFormComponents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormComponents_CreatedById",
                table: "StudioFormComponents",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormKeyboardMappings_CreatedById",
                table: "StudioFormKeyboardMappings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_StudioFormKeyboardMappings_StudioFormComponentId",
                table: "StudioFormKeyboardMappings",
                column: "StudioFormComponentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudioFormKeyboardMappings");

            migrationBuilder.DropTable(
                name: "StudioFormComponents");
        }
    }
}
