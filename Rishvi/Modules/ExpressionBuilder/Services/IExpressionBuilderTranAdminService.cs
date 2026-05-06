using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression builder transactions
/// </summary>
public interface IExpressionBuilderTranAdminService
{
    Task<Result> ListAsync(
        ExpressionBuilderTranFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
}
