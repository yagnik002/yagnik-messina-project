using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;

namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing TaskPriority entities.
/// </summary>
public interface ITaskPriorityService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        TaskPriority dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        TaskPriority dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTaskPriorityAsync(
        TaskPriorityFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
}
