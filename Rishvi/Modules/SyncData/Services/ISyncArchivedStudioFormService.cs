namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync archived studio form.
/// </summary>
public interface ISyncArchivedStudioFormService
{
    Task<Result> ArchivedStudioFormPermanentDelete();
}
