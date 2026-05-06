using Rishvi.Modules.DescriptionLabels.Models.DTOs;

namespace Rishvi.Modules.DescriptionLabels.Services;

/// <summary>
/// Service for handling description label.
/// </summary>
public interface IDescriptionLabelAdminService
{
    Task<Result> ListAsync(
        DescriptionLabelFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        DescriptionLabelCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        DescriptionLabelEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ImportDescriptionLabelAsync(
        List<DescriptionLabelImportCreateDto> dto);
    
    Task<Result> SearchAsync(
        string search);
    
}
