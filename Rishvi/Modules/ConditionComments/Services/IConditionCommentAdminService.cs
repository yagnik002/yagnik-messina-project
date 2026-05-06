using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.Services;

/// <summary>
/// Service for handling condition comment.
/// </summary>
public interface IConditionCommentAdminService
{
    Task<Result> ListAsync(
        ConditionCommentFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        ConditionCommentCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        ConditionCommentEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ImportConditionCommentAsync(
        List<ConditionCommentImportCreateDto> dto);
    
    Task<Result> SearchAsync(
        string search);
}
