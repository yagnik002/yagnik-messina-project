namespace Rishvi.Modules.Sizes.CacheManagers;

/// <summary>
/// Manages the caching of sizes.
/// </summary>
public static class SizeCacheManager
{
	/// <summary>
	/// Clears the cache associated with sizes.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "Size";
}
