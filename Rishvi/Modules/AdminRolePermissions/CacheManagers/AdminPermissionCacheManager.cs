namespace Rishvi.Modules.AdminRolePermissions.CacheManagers;

/// <summary>
/// Manages the caching of admin permissions.
/// </summary>
public static class AdminPermissionCacheManager
{
    /// <summary>
    /// Clears the cache associated with admin permissions.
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
