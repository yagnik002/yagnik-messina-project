using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class removeExpressiontable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Expression");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Expression",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionForApplicableFieldId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionForId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    ExpressionType = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResultValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expression", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expression_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Expression_ExpressionFor_ExpressionForId",
                        column: x => x.ExpressionForId,
                        principalTable: "ExpressionFor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Expression_ExpressionForApplicableField_ExpressionForApplicableFieldId",
                        column: x => x.ExpressionForApplicableFieldId,
                        principalTable: "ExpressionForApplicableField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Expression_CreatedById",
                table: "Expression",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Expression_ExpressionForApplicableFieldId",
                table: "Expression",
                column: "ExpressionForApplicableFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_Expression_ExpressionForId",
                table: "Expression",
                column: "ExpressionForId");
        }
    }
}
