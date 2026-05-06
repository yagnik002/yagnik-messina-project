using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class PrincingDiscounterPricingDataandEceptionlisttableadded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PricingDiscounter",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    ReduceByPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncreaseByPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncreaseByEveryWeeks = table.Column<int>(type: "int", nullable: false),
                    BestOfferAcceptPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingDiscounter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingDiscounter_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExceptionList",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PricingDiscounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExceptionList", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExceptionList_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExceptionList_PricingDiscounter_PricingDiscounterId",
                        column: x => x.PricingDiscounterId,
                        principalTable: "PricingDiscounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PricingData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PricingDiscounterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgeOfListingInWeeks = table.Column<int>(type: "int", nullable: false),
                    PricePercentage = table.Column<decimal>(type: "decimal(18,5)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingData_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PricingData_PricingDiscounter_PricingDiscounterId",
                        column: x => x.PricingDiscounterId,
                        principalTable: "PricingDiscounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExceptionList_CreatedById",
                table: "ExceptionList",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExceptionList_PricingDiscounterId",
                table: "ExceptionList",
                column: "PricingDiscounterId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingData_CreatedById",
                table: "PricingData",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_PricingData_PricingDiscounterId",
                table: "PricingData",
                column: "PricingDiscounterId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingDiscounter_CreatedById",
                table: "PricingDiscounter",
                column: "CreatedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExceptionList");

            migrationBuilder.DropTable(
                name: "PricingData");

            migrationBuilder.DropTable(
                name: "PricingDiscounter");
        }
    }
}
