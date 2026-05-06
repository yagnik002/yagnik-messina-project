namespace Rishvi.Modules.ImageProcessingSettings.CacheManagers;

/// <summary>
/// Manages the caching of image processing settings.
/// </summary>
public static class ImageProcessingSettingsCacheManager
{
    /// <summary>
    /// Clears the cache associated with image processing settings.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// The name of the cache tag.
    /// </summary>
    private const string Name = "ImageProcessingSettings";
}
