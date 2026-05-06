using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression for
/// </summary>
public interface IExpressionForAdminService
{
    Task<Result> ListAsync(
        ExpressionForFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        ExpressionForCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        ExpressionForEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ImportExpressionForAsync(
        List<ExpressionForImportCreateDto> dto);
    
    Task<Result> GetExpressionForDropdown();
}
