using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.Services;


/// <summary>
/// Service responsible for managing TiktokCategory entities.
/// </summary>
public interface ITiktokAdminService
{
    Task<Result> ListAsync(
        TiktokFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTiktokKeyValue(
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        TiktokCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        TiktokEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> ByIdAsync(
        Guid id);
    
}
