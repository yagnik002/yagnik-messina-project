using Hangfire.Server;
using Rishvi.Modules.PricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.SyncData.Services;

public interface ISyncEbayPriceService
{
    Task SyncEbayPrice(List<EbayFile> eBayPriceUpdates, PerformContext performContext);
}
