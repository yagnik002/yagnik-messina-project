namespace Rishvi.Modules.ImageProcessingModels.CacheManagers;

/// <summary>
/// Manages the caching of image processing models.
/// </summary>
public static class ImageProcessingModelsCacheManager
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
    private const string Name = "ImageProcessingModels";
}
