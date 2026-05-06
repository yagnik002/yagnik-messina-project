using Rishvi.Modules.CategoryOptions.Models.DTOs;

namespace Rishvi.Modules.CategoryOptions.Services;

/// <summary>
/// Service for handling category options.
/// </summary>
public interface ICategoryOptionAdminService
{
    Task<Result> ListAsync(
        CategoryOptionFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> CreateAsync(
        CategoryOptionCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        CategoryOptionEditDto dto);
    
    Task<Result> GetCategoryWiseCategoryOptions(
        Guid? Id);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
}
