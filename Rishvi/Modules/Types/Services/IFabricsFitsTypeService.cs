using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Services;

/// <summary>
/// Service for handling FabricsFitsType related operations
/// </summary>
public interface IFabricsFitsTypeService
{
    Task<Result> ListAsync(
        FabricsFitsTypeFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> CreateAsync(
        FabricsFitsTypeCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        FabricsFitsTypeEditDto dto);
    
    Task<Result> GetAllActiveFabricsFitsByCategoryAndEbayCategory(
        GetFabricsFitsTypeDto dto);
    
}
