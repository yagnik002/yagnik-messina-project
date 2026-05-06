namespace Rishvi.Modules.BrandTagsManagement.CacheManagers;

/// <summary>
/// Manages the caching of brand tags.
/// </summary>
public static class BrandTagsManagementCacheManager
{
    /// <summary>
    /// Clears the cache associated with brand tags.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "BrandTags";
}
