using Hangfire.Server;

using Rishvi.Modules.PricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.PricingDiscounters.Services;

/// <summary>
/// Service for managing pricing discounter
/// </summary>
public interface IPricingDiscounterService
{
    Task<Result> CreateAsync(
        PricingDiscounterCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        PricingDiscounterEditDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetAsync();
    
    Result StoreLinnWorkAndEbayFile(PerformContext performContext);
    
    Task<Result> GetFTPFiles();
    
    Task<Result> DownloadFile(
        string fileName, 
        string fileType);
}
