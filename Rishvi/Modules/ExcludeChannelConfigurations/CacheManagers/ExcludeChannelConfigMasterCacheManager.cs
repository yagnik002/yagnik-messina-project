namespace Rishvi.Modules.ExcludeChannelConfigurations.CacheManagers;

/// <summary>
/// Manages the caching of exclude channel configurations.
/// </summary>
public static class ExcludeChannelConfigMasterCacheManager
{
	/// <summary>
	/// Clears the cache associated with exclude channel configurations.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "ExcludeChannelConfigMaster";
}
