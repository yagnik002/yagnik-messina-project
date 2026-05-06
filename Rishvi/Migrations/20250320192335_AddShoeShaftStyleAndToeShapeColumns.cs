using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class AddShoeShaftStyleAndToeShapeColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsShoeShaftStyleIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsToeShapeIdAIData",
                table: "DatabaseForm",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ShoeShaftStyleId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ToeShapeId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShoeShaftStyle",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShoeShaftStyleConfidence",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToeShape",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToeShapeConfidence",
                table: "AisteticData",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsShoeShaftStyleIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "IsToeShapeIdAIData",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ShoeShaftStyleId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ToeShapeId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "ShoeShaftStyle",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ShoeShaftStyleConfidence",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ToeShape",
                table: "AisteticData");

            migrationBuilder.DropColumn(
                name: "ToeShapeConfidence",
                table: "AisteticData");
        }
    }
}
