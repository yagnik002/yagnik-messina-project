using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Services;

/// <summary>
/// Service for handling brand lookup percentage.
/// </summary>
public interface IBrandLookupPercentageService
{
    Task<Result> ListAsync(
        BrandLookupPercentageFilterDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> CreateAsync(
        BrandLookupPercentageCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        BrandLookupPercentageEditDto dto);
    
    Task<Result> ImportPriceSuggestionAsync(
        List<PriceSuggestionImportCreateDto> dto);
}
