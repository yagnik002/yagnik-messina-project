namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync archived database form.
/// </summary>
public interface ISyncArchivedDatabaseFormService
{
    Task<Result> ArchivedDatabaseFormPermanentDelete();
}
