using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class CreatePriceSuggestorLogAndAdReviewColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReview",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewById",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PriceSuggestorLog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NextExecutionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceSuggestorLog", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_ReviewById",
                table: "DatabaseForm",
                column: "ReviewById");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_AdminUser_ReviewById",
                table: "DatabaseForm",
                column: "ReviewById",
                principalTable: "AdminUser",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_AdminUser_ReviewById",
                table: "DatabaseForm");

            migrationBuilder.DropTable(
                name: "PriceSuggestorLog");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_ReviewById",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsReview",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ReviewById",
                table: "DatabaseForm");
        }
    }
}
