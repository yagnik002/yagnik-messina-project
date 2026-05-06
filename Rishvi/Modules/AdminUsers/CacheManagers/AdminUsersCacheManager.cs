namespace Rishvi.Modules.AdminUsers.CacheManagers;

/// <summary>
/// Manages the caching of admin users.
/// </summary>
public static class AdminUsersCacheManager
{
    /// <summary>
    /// Clears the cache associated with admin users.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "AdminUsers";
}
