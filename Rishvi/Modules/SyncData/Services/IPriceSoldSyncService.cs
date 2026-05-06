namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing Price Sold.
/// </summary>
public interface IPriceSoldSyncService
{
    Task<Result> SyncPriceSold();
    Task<Result> SyncPriceRetail();
}
