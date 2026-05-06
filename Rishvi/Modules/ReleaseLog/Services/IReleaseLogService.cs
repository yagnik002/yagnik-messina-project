namespace Rishvi.Modules.ReleaseLog.Services;

/// <summary>
/// Service responsible for managing release logs.
/// </summary>
public interface IReleaseLogService
{
    Task<Result> GetTasksBasedOnVersionId(
        Guid id);
    
    Task<Result> GetTaskTypesBasedOnVersionId(
        Guid id);
}
