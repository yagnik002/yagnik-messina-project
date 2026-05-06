namespace Rishvi.Modules.Types.CacheManagers;

/// <summary>
/// Manages the caching of item types.
/// </summary>
public static class ItemTypeCacheManager
{
	/// <summary>
	/// Clears the cache associated with item types.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "ItemType";
}
