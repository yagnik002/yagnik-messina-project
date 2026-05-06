namespace Rishvi.Modules.Tiktok.CacheManagers;

/// <summary>
/// Manages the caching of TikTok data.
/// </summary>
public static class TiktokCacheManager
{
    /// <summary>
    /// Clears the cache associated with TikTok data.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "Tiktok";
}
