using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class ExcludeChannelConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ExcludeChannelConfig_ExcludeChannelConfigMasterId",
                table: "ExcludeChannelConfig",
                column: "ExcludeChannelConfigMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExcludeChannelConfig_ExcludeChannelConfigMaster_ExcludeChannelConfigMasterId",
                table: "ExcludeChannelConfig",
                column: "ExcludeChannelConfigMasterId",
                principalTable: "ExcludeChannelConfigMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExcludeChannelConfig_ExcludeChannelConfigMaster_ExcludeChannelConfigMasterId",
                table: "ExcludeChannelConfig");

            migrationBuilder.DropIndex(
                name: "IX_ExcludeChannelConfig_ExcludeChannelConfigMasterId",
                table: "ExcludeChannelConfig");
        }
    }
}
