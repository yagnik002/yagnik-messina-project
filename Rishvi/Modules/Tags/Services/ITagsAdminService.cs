using Rishvi.Modules.Tags.Models.DTOs;

namespace Rishvi.Modules.Tags.Services;


/// <summary>
/// Service responsible for managing tags.
/// </summary>
public interface ITagsAdminService
{
    Task<Result> ListAsync(
        TagsFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetTagsKeyValue(
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        TagsCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        TagsEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> SearchAsync(
        string search);
}
