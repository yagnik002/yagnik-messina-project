namespace Rishvi;

/// <summary>
/// Migration Extension
/// </summary>
public static class MigrationExtension
{
    /// <summary>
    /// Executes the migration.
    /// </summary>
    /// <param name="connection"></param>
    public static void ExecuteMigration(string connection)
    {
        var contextOptions = new DbContextOptionsBuilder<SqlContext>()
            .UseSqlServer(connection).Options;

        using var context = new SqlContext(contextOptions);

        context.Database.Migrate();
    }
}
