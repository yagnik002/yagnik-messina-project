namespace Rishvi.Modules.ShopifyPricingDiscounters.CacheManagers;

/// <summary>
/// Manages the caching of Shopify pricing discounters.
/// </summary>
public static class ShopifyPricingDiscounterCacheManager
{
    /// <summary>
    /// Clears the cache associated with Shopify pricing discounters.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "ShopifyPricingDiscounter";
}
