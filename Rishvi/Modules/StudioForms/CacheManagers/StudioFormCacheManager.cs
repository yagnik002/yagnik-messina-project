namespace Rishvi.Modules.StudioForms.CacheManagers;

/// <summary>
/// Manages the caching of studio forms.
/// </summary>
public static class StudioFormCacheManager
{
	/// <summary>
	/// Clears the cache associated with studio forms.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "StudioForm";
}
