using Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Services;

/// <summary>
/// Service for managing ShopifyPricingDiscounter
/// </summary>
public interface IShopifyPricingDiscounterService
{
    Task<Result> CreateAsync(
        ShopifyPricingDiscounterCreateDto dto, 
        IHeaderDictionary header);
    
    Task<Result> EditAsync(
        ShopifyPricingDiscounterEditDto dto, 
        IHeaderDictionary header);
    
    Task<Result> GetAsync();
    
    Result StoreLinnWorkAndShopifFile();
    
    Task<Result> GetFTPFiles();
    
    Task<Result> DownloadFile(
        string fileName, 
        string fileType);
}
