using Rishvi.Modules.Tasks.Models.DTO;
using Task = Rishvi.Modules.Tasks.Models.Task;
namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing tasks.
/// </summary>
public interface ITaskService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        Task dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        Task dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTasksAsync(
        TaskFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
}
