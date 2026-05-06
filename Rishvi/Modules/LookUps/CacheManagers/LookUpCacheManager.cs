namespace Rishvi.Modules.LookUps.CacheManagers;

/// <summary>
/// Manages the caching of lookups.
/// </summary>
public static class LookUpCacheManager
{
	/// <summary>
	/// Clears the cache associated with lookups.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "LookUp";
}
