namespace Rishvi.Modules.Tags.CacheManagers;

/// <summary>
/// Manages the caching of tags.
/// </summary>
public static class TagsCacheManager
{
    /// <summary>
    /// Clears the cache associated with tags.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "Tags";
}
