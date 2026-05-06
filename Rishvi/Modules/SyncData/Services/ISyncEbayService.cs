using Hangfire.Server;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync ebay.
/// </summary>
public interface ISyncEbayService
{
    Task<Result> EbayEndListingAndReListing();
    
    void SyncAllEBayTemplate(
        int pageNumber, 
        string token, 
        PerformContext context);
    
    void SyncEBayTemplates(
        PerformContext context);
    
    void SyncAllArchivedProducts(
        int pageNumber, 
        PerformContext context);
    
    void SyncArchivedProduct(
        PerformContext context);
    
    void SyncDeleteEbayTemplate(
        PerformContext context);
    
    void EbayEndAndReListingProduct(
        PerformContext context);
}
