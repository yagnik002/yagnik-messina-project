using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Services;

/// <summary>
/// Interface for handling studio forms.
/// </summary>
public interface IStudioFormService
{
    Task<Result> GetTagsByStudio(
        Guid studioid, 
        DateTime date);
    
    Task<Result> UpdateTagsAsync(
        DatabaseFormTagsDto dto);
    
    Task<Result> GetStudioFormGroupByAsync(
        StudioFormGroupByFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ListAsync(
        StudioFormFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetPreviousNextStudioForms(
        StudioFormFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> CreateAsync(
        StudioFormCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        StudioFormEditDto dto, 
        IHeaderDictionary header);
    
    Task<Result> ImportStudioFormAsync(
        List<StudioFormImportCreateDto> dto);
    
    Task<Result> RecoverStudioFormsListAsync(
        Guid userId, 
        Guid studioId, 
        string date, 
        IHeaderDictionary header);
    
    Task<Result> DeleteStudioFormsGroupListAsync(
        Guid userId, 
        Guid studioId, 
        string date, 
        IHeaderDictionary header);
    
    Task<Result> ArchiveAsync(
        IdsDtoWithFlag dto);
    
    Task<Result> ArchiveStudioFormsGroupListAsync(
        Guid userId, 
        Guid studioId, 
        string date, 
        bool isArchive, 
        IHeaderDictionary header);
    
    Task<Result> SaveStudioFormAssignUsers(
        List<StudioFormAssignUserDto> dto, 
        IHeaderDictionary header);
    
    Task<Result> GetStudioFormAssignUsers(
        Guid studioId, 
        DateTime date);

    Task<Result> GetStudioFormIdBySkuAsync(
        string sku);
    
    Task<Result> GetStudioFormUserIdStudioIdAndDateBySkuAsync(
        string sku);
}
