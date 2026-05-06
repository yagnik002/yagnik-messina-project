namespace Rishvi.Modules.StudioForms.CacheManagers;

/// <summary>
/// Manages the caching of studio form category option details.
/// </summary>
public static class StudioFormCategoryOptionDetailCacheManager
{
	/// <summary>
	/// Clears the cache associated with studio form category option details.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "StudioFormCategoryOptionDetail";
}
