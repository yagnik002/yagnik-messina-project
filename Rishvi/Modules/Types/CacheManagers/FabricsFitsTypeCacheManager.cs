namespace Rishvi.Modules.Types.CacheManagers;

/// <summary>
/// Manages the caching of fabric fits types.
/// </summary>
public static class FabricsFitsTypeCacheManager
{
	/// <summary>
	/// Clears the cache associated with fabric fits types.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "FabricsFitsType";
}
