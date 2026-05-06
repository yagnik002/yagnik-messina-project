using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.Services;

/// <summary>
/// Service for managing sizes
/// </summary>
public interface ISizeAdminService
{
    Task<Result> ListAsync(
        SizeFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> CreateAsync(
        SizeCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        SizeEditDto dto);
    
    Task<Result> GetGenderAsync();
    
    Task<Result> GetAllActiveSizeByCategoryAndGender(
        GetSizeDto dto);
    
    Task<Result> GetAllSizesAsync();
    
    Task<Result> ImportSizeAsync(
        List<SizeImportCreateDto> dto);
    
}
