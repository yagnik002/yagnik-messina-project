using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Services;

/// <summary>
/// Service for handling FeaturesType operations.
/// </summary>
public interface IFeaturesTypeService
{
    Task<Result> ListAsync(
        FeaturesTypeFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> CreateAsync(
        FeaturesTypeCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        FeaturesTypeEditDto dto);
    
    Task<Result> GetAllActiveFeaturesByCategoryAndEbayCategory(
        GetFeaturesTypeDto dto);
    
}
