using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression builder
/// </summary>
public interface IExpressionBuilderAdminService
{
    Task<Result> ListAsync(
        ExpressionBuilderFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        ExpressionBuilderCustomDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ExportDataForDatabaseForm(
        Guid userId, 
        Guid studioId, 
        string date, 
        IHeaderDictionary header);
}
