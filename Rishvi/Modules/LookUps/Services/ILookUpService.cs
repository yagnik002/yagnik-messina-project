using Rishvi.Modules.LookUps.Models.DTOs;

namespace Rishvi.Modules.LookUps.Services;

/// <summary>
/// Service for managing lookups
/// </summary>
public interface ILookUpService
{
    Task<Result> ListAsync(
        LookUpFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> CreateAsync(
        LookUpCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        LookUpEditDto dto);
    
    Task<Result> EditDeleteAsync(
        LookUpEditDeleteDto dto);
    
    Task<Result> GetAllLookUpMaster();
    
    Task<Result> GetAllLookUp();
    
    Task<Result> GetLookUpForDropdown(
        int Id);
    
    Task<Result> GetStudioLookUpForDropdown(
        int Id);
    
    Task<Result> ImportLookUpsAsync(
        List<LookUpCreateDto> dto);
}
