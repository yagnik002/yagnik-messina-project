using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExpressionBuilderAndExpressionBuilderTranTableAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExpressionBuilder",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionForId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpressionResult = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpressionBuilder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpressionBuilder_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ExpressionBuilder_ExpressionFor_ExpressionForId",
                        column: x => x.ExpressionForId,
                        principalTable: "ExpressionFor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ExpressionBuilderTran",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionBuilderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpressionForApplicableFieldId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpressionBuilderTran", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpressionBuilderTran_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ExpressionBuilderTran_ExpressionBuilder_ExpressionBuilderId",
                        column: x => x.ExpressionBuilderId,
                        principalTable: "ExpressionBuilder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ExpressionBuilderTran_ExpressionForApplicableField_ExpressionForApplicableFieldId",
                        column: x => x.ExpressionForApplicableFieldId,
                        principalTable: "ExpressionForApplicableField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionBuilder_CreatedById",
                table: "ExpressionBuilder",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionBuilder_ExpressionForId",
                table: "ExpressionBuilder",
                column: "ExpressionForId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionBuilderTran_CreatedById",
                table: "ExpressionBuilderTran",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionBuilderTran_ExpressionBuilderId",
                table: "ExpressionBuilderTran",
                column: "ExpressionBuilderId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpressionBuilderTran_ExpressionForApplicableFieldId",
                table: "ExpressionBuilderTran",
                column: "ExpressionForApplicableFieldId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExpressionBuilderTran");

            migrationBuilder.DropTable(
                name: "ExpressionBuilder");
        }
    }
}
