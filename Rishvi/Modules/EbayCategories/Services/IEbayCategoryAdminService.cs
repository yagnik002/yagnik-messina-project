using Rishvi.Modules.EbayCategories.Models.DTOs;

namespace Rishvi.Modules.EbayCategories.Services;

/// <summary>
/// Service for handling ebay category.
/// </summary>
public interface IEbayCategoryAdminService
{
    Task<Result> ListAsync(
        EbayCategoryFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetEbaytiktokCategoriesAsync();
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> CreateAsync(
        EbayCategoryCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        EbayCategoryEditDto dto);
    
    Task<Result> GetAllEbayCategoryOfCategoryAsync(
        Guid Id);
    
    Task<Result> GetEbayCategoryFromGenderAndCategory(
        Guid categoryId, 
        Guid genderId);
    
    Task<Result> ImportEbayCategoryAsync(
        List<EbayCategoryImportCreateDto> dto);
}
