namespace Rishvi.Modules.Types.CacheManagers;

/// <summary>
/// Manages the caching of feature types.
/// </summary>
public static class FeaturesTypeCacheManager
{
	/// <summary>
	/// Clears the cache associated with feature types.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "FeaturesType";
}
