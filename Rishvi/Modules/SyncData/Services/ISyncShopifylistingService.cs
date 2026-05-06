using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service for managing sync shopify and ebay listing
/// </summary>
public interface ISyncShopifylistingService
{
    Task<Result> CreateShopifylisting();
    
    Task<Result> CreateEbaylisting();
    
    Task<Result> GetShopifyAndEbayListingAsync(
        ShopifyAndEbayListingFilterDto filterDto);
    
    Task<Result> DeletedEbayListingAsync(
        DeleteTemplateRequestDto filterDto);
    
    Task<Result> EbayEndAndRelistAsync(
        EbayEndAndRelistRequestDto filterDto);
    
    Task<Result> GetProcessTypeDropdown();
    
    Task<Result> GetListingTypeDropdown();
    
    Task<Result> GetTodayProcessedShopifyAndEbayCount();
}
