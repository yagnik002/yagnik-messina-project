namespace Rishvi.Modules.EbayScrapeSettings.CacheManagers;

/// <summary>
/// Manages the caching of eBay scrape settings.
/// </summary>
public static class EbayScrapeSettingCacheManager
{
    /// <summary>
    /// Clears the cache associated with eBay scrape settings.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "EbayScrapeSetting";
}
