using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations
{
    public partial class autoCompleteforDBform : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConditionCommentIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionLabelIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotesIds",
                table: "DatabaseForm",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConditionCommentIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "DescriptionLabelIds",
                table: "DatabaseForm");

            migrationBuilder.DropColumn(
                name: "NotesIds",
                table: "DatabaseForm");
        }
    }
}
