using Rishvi.Modules.BrandTagsManagement.Models.DTOs;

namespace Rishvi.Modules.BrandTagsManagement.Services;

/// <summary>
/// Service for handling brand tags.
/// </summary>
public interface IBrandTagsAdminService
{
    Task<Result> ListAsync(
        BrandTagsFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        BrandTagsCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        BrandTagsEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> GetAllBrand();
    
    Task<List<string>> GetTagsByBrandId(
        Guid id);
}
