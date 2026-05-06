namespace Rishvi.Modules.Users.CacheManagers;

/// <summary>
/// Manages the caching of user administration data.
/// </summary>
public static class UserAdminCacheManager
{
    /// <summary>
    /// Clears the cache associated with user administration data.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "Users";
}
