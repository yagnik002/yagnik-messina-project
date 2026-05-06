namespace Rishvi.Modules.DescriptionLabels.CacheManagers;

/// <summary>
/// Manages the caching of description labels.
/// </summary>
public static class DescriptionLabelCacheManager
{
    /// <summary>
    /// Clears the cache associated with description labels.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "DescriptionLabel";
}
