using Rishvi.Modules.Tasks.Models.DTO;
using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;

namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing Task Status.
/// </summary>
public interface ITaskStatusService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        TaskStatus dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        TaskStatus dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTaskStatusAsync(
        TaskStatusFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
}
