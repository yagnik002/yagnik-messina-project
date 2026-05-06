using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.Services;

/// <summary>
/// Service responsible for managing EbayScrapeSetting
/// </summary>
public interface IEbayScrapeSettingAdminService
{
    Task<Result> ListAsync(
        EbayScrapeSettingFilterDto dto, 
        IHeaderDictionary header);
    
    Task<Result> CreateAsync(
        EbayScrapeSettingCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        EbayScrapeSettingEditDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ImportEbayScrapeSettingAsync(
        List<EbayScrapeSettingImportCreateDto> dto);
    
    Task<Result> UpdateSystemId();
    
    Task<Result> UpdateExistingRecordSystemId();
    
    Task<Result> ScrapeOverview();
    
    Task<Result> EbayScrapeDataList(
        EbayScrapeListFilterDto ebayScrapeListFilterDto);
    
}
