using Rishvi.Modules.Tasks.Models.DTOs;
using Version = Rishvi.Modules.Tasks.Models.Version;
namespace Rishvi.Modules.Tasks.Services;

/// <summary>
/// Service responsible for managing Version.
/// </summary>
public interface IVersionService
{
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        Version dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        Version entity, 
        IHeaderDictionary header);
    
    Task<Result> GetVersionsAsync(
        VersionFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Version> GetCurrentVersion();
}
