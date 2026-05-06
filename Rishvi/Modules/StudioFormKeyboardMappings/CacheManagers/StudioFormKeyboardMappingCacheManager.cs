namespace Rishvi.Modules.StudioFormKeyboardMappings.CacheManagers;

/// <summary>
/// Manages the caching of StudioFormKeyboardMappings.
/// </summary>
public static class StudioFormKeyboardMappingCacheManager
{
    /// <summary>
    /// Clears the cache associated with StudioFormKeyboardMappings.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// The name of the cache tag.
    /// </summary>
    private const string Name = "StudioFormKeyboardMappings";
}
