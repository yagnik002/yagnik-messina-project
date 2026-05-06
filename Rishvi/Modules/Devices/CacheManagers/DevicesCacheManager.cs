namespace Rishvi.Modules.Devices.CacheManagers;

/// <summary>
/// Manages the caching of devices.
/// </summary>
public static class DevicesCacheManager
{
    /// <summary>
    /// Clears the cache associated with devices.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// The name of the cache tag.
    /// </summary>
    private const string Name = "Devices";
}
