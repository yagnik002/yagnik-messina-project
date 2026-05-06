namespace Rishvi.Modules.ExpressionBuilder.CacheManagers;

/// <summary>
/// Manages the caching of expressions for applicable fields.
/// </summary>
public static class ExpressionForApplicableFieldCacheManager
{
    /// <summary>
    /// Clears the cache associated with expressions for applicable fields.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "ExpressionForApplicableField";
}
