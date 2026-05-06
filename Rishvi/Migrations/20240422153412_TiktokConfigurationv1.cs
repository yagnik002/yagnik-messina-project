using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class TiktokConfigurationv1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiktokConfiguration",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    Pricing = table.Column<decimal>(type: "decimal(18,5)", nullable: false),
                    NoOfTtemplateCreation = table.Column<int>(type: "int", nullable: false),
                    ChannelTitleAdjustmentPrefix = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ChannelTitleAdjustmentSuffix = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SKUExclusionList = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TitleExclusionList = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiktokConfiguration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiktokConfiguration_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TiktokConfiguration_CreatedById",
                table: "TiktokConfiguration",
                column: "CreatedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TiktokConfiguration");
        }
    }
}
