namespace Rishvi.Modules.TiktokConfiguration.CacheManagers;

/// <summary>
/// Manages the caching of TikTok configurations.
/// </summary>
public static class TiktokConfigurationCacheManager
{
    /// <summary>
    /// Clears the cache associated with TikTok configurations.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "TiktokConfiguration";
}
