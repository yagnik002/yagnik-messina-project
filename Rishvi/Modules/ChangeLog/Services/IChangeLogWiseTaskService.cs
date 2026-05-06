using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ChangeLog.Models.DTO;

namespace Rishvi.Modules.ChangeLog.Services;

/// <summary>
/// Service for handling change log.
/// </summary>
public interface IChangeLogWiseTaskService
{
        Task<Result> DeleteAsync(
            IList<Guid> ids);
        
        Task<Result> CreateAsync(
            List<ChangeLogWiseTask> dto, 
            IHeaderDictionary header);
        
        Task<Result> EditAsync(
            ChangeLogWiseTask changeLogWiseTasks, 
            IHeaderDictionary header);
        
        Task<Result> GetChangeLogWiseTaskAsync(
            ChangeLogWiseTaskFilterDto dto, 
            IHeaderDictionary header);
        
        Task<Result> ByIdAsync(
            Guid id);
}
