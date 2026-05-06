namespace Rishvi.Modules.AdminRolePermissions.CacheManagers;

/// <summary>
/// Manages the cache for admin roles.
/// </summary>
public static class AdminRoleCacheManager
{
    /// <summary>
    /// Clears the cache associated with admin roles.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "List";
}
