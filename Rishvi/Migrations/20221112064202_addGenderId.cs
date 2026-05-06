using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class addGenderId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Size");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "ItemType");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "FeaturesType");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "FabricsFitsType");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "EbayCategory");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "StudioForm",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "Size",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "ItemType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "FeaturesType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "FabricsFitsType",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "EbayCategory",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "GenderId",
                table: "DatabaseForm",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudioForm_GenderId",
                table: "StudioForm",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Size_GenderId",
                table: "Size",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemType_GenderId",
                table: "ItemType",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FeaturesType_GenderId",
                table: "FeaturesType",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_FabricsFitsType_GenderId",
                table: "FabricsFitsType",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_EbayCategory_GenderId",
                table: "EbayCategory",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_DatabaseForm_GenderId",
                table: "DatabaseForm",
                column: "GenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_DatabaseForm_LookUp_GenderId",
                table: "DatabaseForm",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EbayCategory_LookUp_GenderId",
                table: "EbayCategory",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FabricsFitsType_LookUp_GenderId",
                table: "FabricsFitsType",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_FeaturesType_LookUp_GenderId",
                table: "FeaturesType",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemType_LookUp_GenderId",
                table: "ItemType",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Size_LookUp_GenderId",
                table: "Size",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_StudioForm_LookUp_GenderId",
                table: "StudioForm",
                column: "GenderId",
                principalTable: "LookUp",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DatabaseForm_LookUp_GenderId",
                table: "DatabaseForm");

            migrationBuilder.DropForeignKey(
                name: "FK_EbayCategory_LookUp_GenderId",
                table: "EbayCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_FabricsFitsType_LookUp_GenderId",
                table: "FabricsFitsType");

            migrationBuilder.DropForeignKey(
                name: "FK_FeaturesType_LookUp_GenderId",
                table: "FeaturesType");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemType_LookUp_GenderId",
                table: "ItemType");

            migrationBuilder.DropForeignKey(
                name: "FK_Size_LookUp_GenderId",
                table: "Size");

            migrationBuilder.DropForeignKey(
                name: "FK_StudioForm_LookUp_GenderId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_StudioForm_GenderId",
                table: "StudioForm");

            migrationBuilder.DropIndex(
                name: "IX_Size_GenderId",
                table: "Size");

            migrationBuilder.DropIndex(
                name: "IX_ItemType_GenderId",
                table: "ItemType");

            migrationBuilder.DropIndex(
                name: "IX_FeaturesType_GenderId",
                table: "FeaturesType");

            migrationBuilder.DropIndex(
                name: "IX_FabricsFitsType_GenderId",
                table: "FabricsFitsType");

            migrationBuilder.DropIndex(
                name: "IX_EbayCategory_GenderId",
                table: "EbayCategory");

            migrationBuilder.DropIndex(
                name: "IX_DatabaseForm_GenderId",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "StudioForm");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "Size");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "ItemType");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "FeaturesType");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "FabricsFitsType");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "EbayCategory");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "DatabaseForm");

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "StudioForm",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "Size",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "ItemType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "FeaturesType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "FabricsFitsType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "EbayCategory",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "DatabaseForm",
                type: "int",
                nullable: true);
        }
    }
}
