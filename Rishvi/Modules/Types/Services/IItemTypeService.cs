using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Services;

/// <summary>
/// Service responsible for managing item types.
/// </summary>
public interface IItemTypeService
{
    Task<Result> ListAsync(
        ItemTypeFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> CreateAsync(
        ItemTypeCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        ItemTypeEditDto dto);
    
    Task<Result> GetAllActiveItemByCategoryAndEbayCategory(
        GetItemTypeDto dto);
}
