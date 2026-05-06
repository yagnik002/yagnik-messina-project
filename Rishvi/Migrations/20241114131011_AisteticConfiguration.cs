using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AisteticConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AisteticData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    DatabaseFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AisteticId = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AnnotatedImg = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Accents = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Closure = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Colour = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EbayCategory = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FabricType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Features = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Fit = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Neckline = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Pattern = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SleeveLength = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Style = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Measurements = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: true),
                    Complete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AisteticData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AisteticData_DatabaseForm_DatabaseFormId",
                        column: x => x.DatabaseFormId,
                        principalTable: "DatabaseForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AisteticData_DatabaseFormId",
                table: "AisteticData",
                column: "DatabaseFormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AisteticData");
        }
    }
}
