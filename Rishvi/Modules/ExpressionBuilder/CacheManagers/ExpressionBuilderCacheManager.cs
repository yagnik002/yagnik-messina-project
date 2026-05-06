namespace Rishvi.Modules.ExpressionBuilder.CacheManagers;

/// <summary>
/// Manages the caching of expression builders.
/// </summary>
public static class ExpressionBuilderCacheManager
{
    /// <summary>
    /// Clears the cache associated with expression builders.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "ExpressionBuilder";
}
