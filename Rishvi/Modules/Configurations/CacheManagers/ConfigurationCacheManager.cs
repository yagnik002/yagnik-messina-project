namespace Rishvi.Modules.Configurations.CacheManagers;

/// <summary>
/// Manages the caching of configurations.
/// </summary>
public static class ConfigurationCacheManager
{
    /// <summary>
    /// Clears the cache associated with configurations.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "Configurations";
}
