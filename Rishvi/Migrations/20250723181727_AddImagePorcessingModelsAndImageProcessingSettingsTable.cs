using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePorcessingModelsAndImageProcessingSettingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ImageProcessingModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageProcessingModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImageProcessingModels_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ImageProcessingSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ImageType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageNumber = table.Column<int>(type: "int", nullable: false),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShouldEnhance = table.Column<bool>(type: "bit", nullable: false),
                    OperationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageNumberToReplaceWith = table.Column<int>(type: "int", nullable: true),
                    ImageProcessingModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PromptPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Prompt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageProcessingSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImageProcessingSettings_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ImageProcessingSettings_ImageProcessingModels_ImageProcessingModelId",
                        column: x => x.ImageProcessingModelId,
                        principalTable: "ImageProcessingModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImageProcessingModels_CreatedById",
                table: "ImageProcessingModels",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ImageProcessingSettings_CreatedById",
                table: "ImageProcessingSettings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ImageProcessingSettings_ImageProcessingModelId",
                table: "ImageProcessingSettings",
                column: "ImageProcessingModelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImageProcessingSettings");

            migrationBuilder.DropTable(
                name: "ImageProcessingModels");
        }
    }
}
