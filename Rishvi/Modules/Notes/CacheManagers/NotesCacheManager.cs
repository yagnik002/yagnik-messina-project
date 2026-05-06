namespace Rishvi.Modules.Notes.CacheManagers;

/// <summary>
/// Manages the caching of notes.
/// </summary>
public static class NotesCacheManager
{
    /// <summary>
    /// Clears the cache associated with notes.
    /// </summary>
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }

    /// <summary>
    /// Gets or sets the name of the cache tag.
    /// </summary>
    public static string Name { get; set; } = "Notes";
}
