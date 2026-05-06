namespace Rishvi.Modules.ReleaseNotes.CacheManagers;

/// <summary>
/// Manages the caching of Rlease Notes.
/// </summary>
public static class ReleaseNotesCacheManager
{
    private const string Name = "ReleaseNotes";

    /// <summary>
    /// Clears the cache associated with Release notes.
    /// </summary>        
    public static void ClearCache()
    {
        QueryCacheManager.ExpireTag(Name);
    }
}
