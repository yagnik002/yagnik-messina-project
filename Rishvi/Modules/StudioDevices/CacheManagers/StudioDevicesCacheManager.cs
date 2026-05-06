namespace Rishvi.Modules.StudioDevices.CacheManagers;

/// <summary>
/// Manages the caching of reasons.
/// </summary>
public static class StudioDevicesCacheManager
{
    /// <summary>
    /// Clears the cache associated with reasons.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// The name of the cache tag.
    /// </summary>
    private const string Name = "StudioDevices";
}
