using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rishvi.Migrations.SqlFiles
{
    public partial class AllSPChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            string[] spfiles = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Migrations", "SqlFiles", "Stored Procedures"));
            foreach (var item in spfiles)
            {
                migrationBuilder.Sql(File.ReadAllText(item));
                Console.WriteLine(item);
            }

            string[] functionfiles = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Migrations", "SqlFiles", "Functions"));
            foreach (var item in functionfiles)
            {
                migrationBuilder.Sql(File.ReadAllText(item));
                Console.WriteLine(item);
            }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
