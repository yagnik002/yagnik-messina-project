namespace Rishvi.Modules.DatabaseForms.CacheManagers;

/// <summary>
/// Manages the caching of database forms.
/// </summary>
public static class DatabaseFormCacheManager
{
	/// <summary>
	/// Clears the cache associated with database forms.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "DatabaseForm";
}
