using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Services;

/// <summary>
/// Service for handling studio in use.
/// </summary>
public interface IStudioInUseService
{
    Task<Result> GetAllStudioInUse();
    
    Task<Result> AddStudioInUse(
        Guid studioId, 
        IHeaderDictionary header);
    
    Task<Result> RemoveStudioInUse(
        Guid studioId, 
        IHeaderDictionary header);
    
    Task<Result> ListAsync(
        StudioInUseFilterDto filterDto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
}
