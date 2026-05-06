using Rishvi.Modules.Core.Helpers;

namespace Rishvi;

/// <summary>
/// Seed Extension
/// </summary>
public static class SeedExtension
{
    /// <summary>
    /// Executes the seeds.
    /// </summary>
    /// <param name="connection"></param>
    public static void ExecuteSeeds(string connection)
    {
        var contextOptions = new DbContextOptionsBuilder<SqlContext>()
            .UseSqlServer(connection).Options;

        using var context = new SqlContext(contextOptions);

        context.Database.EnsureCreated();

        ObjectHelper
            .GetEnumerableOfType<BaseSeed>(context)
            .ForEach(seedClass => seedClass.Seed());

        NestedSet
            .BuildTree(context, "AdminPermission");
    }
}
