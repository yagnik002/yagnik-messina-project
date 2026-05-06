using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddCollectItemsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMovedToCollectItems",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "CollectItem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    StudioName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BinRack = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    IsCollected = table.Column<bool>(type: "bit", nullable: false),
                    CollectedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CollectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DatabaseFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GetDate()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CollectItem_AdminUser_CollectedById",
                        column: x => x.CollectedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CollectItem_AdminUser_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CollectItem_AdminUser_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AdminUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CollectItem_DatabaseForm_DatabaseFormId",
                        column: x => x.DatabaseFormId,
                        principalTable: "DatabaseForm",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CollectItem_CollectedById",
                table: "CollectItem",
                column: "CollectedById");

            migrationBuilder.CreateIndex(
                name: "IX_CollectItem_CreatedById",
                table: "CollectItem",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_CollectItem_DatabaseFormId",
                table: "CollectItem",
                column: "DatabaseFormId");

            migrationBuilder.CreateIndex(
                name: "IX_CollectItem_DeletedById",
                table: "CollectItem",
                column: "DeletedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectItem");

            migrationBuilder.DropColumn(
                name: "IsMovedToCollectItems",
                table: "DatabaseForm");
        }
    }
}
