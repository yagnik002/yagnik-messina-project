namespace Rishvi.Modules.CollectItems.CacheManagers;

/// <summary>
/// Manages the caching of collect items.
/// </summary>
public static class CollectItemCacheManager
{
    /// <summary>
    /// The name of the cache tag for collect items.
    /// </summary>
    private const string Name = "CollectItem";

    /// <summary>
    /// Clears the cache associated with collect items.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }
}
