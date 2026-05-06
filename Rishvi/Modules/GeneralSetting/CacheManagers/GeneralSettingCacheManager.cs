namespace Rishvi.Modules.GeneralSetting.CacheManagers;

/// <summary>
/// Manages the caching of general settings.
/// </summary>
public static class GeneralSettingCacheManager
{
    /// <summary>
    /// Clears the cache associated with general settings.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "GeneralSetting";
}
