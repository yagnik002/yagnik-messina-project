namespace Rishvi.Modules.SyncData.Models.DTOs;

public class ShopifyAndEbayListingFilterDto : BaseFilterDto
{
    public ShopifyAndEbayListingFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string SKU { get; set; }
    public ProcessTypeEnum? ListingStatus { get; set; }
    public ListingTypeEnum? ListingType { get; set; }
}
