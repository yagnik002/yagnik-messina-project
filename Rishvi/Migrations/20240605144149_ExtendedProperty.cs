using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExtendedProperty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExtendedProperties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    SKU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ArmpitToArmpit = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Length = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CollarToHem = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UKShoeSize = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Rise = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UsShoeSize = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SoleLength = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Height = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Width = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ChestSize = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Waist = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ArmpitToCuff = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EUShoeSize = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Circumference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HeelHight = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Size = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EbayCategoryId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtendedProperties", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtendedProperties");
        }
    }
}
