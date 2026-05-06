using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ChangeLog.Models.DTO;

namespace Rishvi.Modules.ChangeLog.Services;


/// <summary>
/// Service for handling change log.
/// </summary>
public interface IChangeLogService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        ChangeLogs dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        ChangeLogs dto, 
        IHeaderDictionary header);
    
    Task<Result> GetChangeLogsAsync(
        ChangeLogFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
}
