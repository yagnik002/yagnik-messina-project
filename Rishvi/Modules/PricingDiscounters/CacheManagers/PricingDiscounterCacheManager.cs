namespace Rishvi.Modules.PricingDiscounters.CacheManagers;

/// <summary>
/// Manages the caching of pricing discounters.
/// </summary>
public static class PricingDiscounterCacheManager
{
    /// <summary>
    /// Clears the cache associated with pricing discounters.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "PricingDiscounter";
}
