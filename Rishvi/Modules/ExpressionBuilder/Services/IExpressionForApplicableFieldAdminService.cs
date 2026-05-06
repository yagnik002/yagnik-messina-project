using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression for applicable field
/// </summary>
public interface IExpressionForApplicableFieldAdminService
{
    Task<Result> ListAsync(
        ExpressionForApplicableFieldFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        ExpressionForApplicableFieldCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        ExpressionForApplicableFieldEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> EditDeleteAsync(
        Guid id, 
        Guid deleteId);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ImportExpressionForApplicableFieldAsync(
        List<ExpressionForApplicableFieldImportCreateDto> dto);
    
    Task<Result> GetExpressionForApplicableFieldForDropdown();
    
    Task<Result> GetAllTableNames();
    
    Task<Result> GetAllColumnNamesByTable(
        string tableName);
}
