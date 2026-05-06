using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;

namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing Task Type.
/// </summary>
public interface ITaskTypeService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        TaskType dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        TaskType dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTaskTypeAsync(
        TaskTypeFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
}
