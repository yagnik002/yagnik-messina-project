namespace Rishvi.Modules.EbayCategories.CacheManagers;

/// <summary>
/// Manages the caching of eBay categories.
/// </summary>
public static class EbayCategoryCacheManager
{
	/// <summary>
	/// Clears the cache associated with eBay categories.
	/// </summary>
	public static void ClearCache()
	{
		QueryCacheManager.ExpireTag(Name);
	}

	/// <summary>
	/// Gets or sets the name of the cache tag.
	/// </summary>
	public static string Name { get; set; } = "EbayCategory";
}
