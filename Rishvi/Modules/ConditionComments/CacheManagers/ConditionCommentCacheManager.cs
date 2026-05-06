namespace Rishvi.Modules.ConditionComments.CacheManagers;

/// <summary>
/// Manages the caching of condition comments.
/// </summary>
public static class ConditionCommentCacheManager
{
    /// <summary>
    /// Clears the cache associated with condition comments.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "ConditionComment";
}
