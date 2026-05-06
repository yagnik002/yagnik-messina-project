using Rishvi.Migrations;
using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.SyncData.Mappers;

/// <summary>
/// Contains mapping profile for ShopifyAndEbayListing.
/// </summary>
public class ShopifyAndEbayListingMapper : Profile
{
    public ShopifyAndEbayListingMapper()
    {
        CreateMap<ShopifyAndEbayListing, ShopifyAndEbayListingDto>();
    }
}
