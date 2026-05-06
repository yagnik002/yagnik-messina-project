namespace Rishvi.Modules.EmailTemplates.CacheManagers;

/// <summary>
/// Manages the caching of email templates.
/// </summary>
public static class EmailTemplateCacheManager
{
    /// <summary>
    /// Clears the cache associated with email templates.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets the name of the cache tag for email templates.
    /// </summary>
    public static readonly string Name = "EmailTemplates";
}
