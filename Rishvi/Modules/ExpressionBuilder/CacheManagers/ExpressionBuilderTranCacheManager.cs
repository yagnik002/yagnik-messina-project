namespace Rishvi.Modules.ExpressionBuilder.CacheManagers;

/// <summary>
/// Manages the caching of expression builder transactions.
/// </summary>
public static class ExpressionBuilderTranCacheManager
{
    /// <summary>
    /// Clears the cache associated with expression builder transactions.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "ExpressionBuilderTran";
}
