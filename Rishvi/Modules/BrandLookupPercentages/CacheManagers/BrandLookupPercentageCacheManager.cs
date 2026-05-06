namespace Rishvi.Modules.BrandLookupPercentages.CacheManagers;

/// <summary>
/// Manages the caching of brand lookup percentages.
/// </summary>
public static class BrandLookupPercentageCacheManager
{
    /// <summary>
    /// Clears the cache associated with brand lookup percentages.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "BrandLookupPercentage";
}
