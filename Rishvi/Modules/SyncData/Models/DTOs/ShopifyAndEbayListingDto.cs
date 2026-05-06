namespace Rishvi.Modules.SyncData.Models.DTOs;


public class ShopifyAndEbayListingDto
{
    public Guid Id { get; set; }
    public int ItemID { get; set; }
    public string SKU { get; set; }
    public string Title { get; set; }
    public ProcessTypeEnum ListingStatus { get; set; }
    public int Quantity { get; set; }
    public string ErrorMsg { get; set; }
    public DateTime? CreatedAt { get; set; }
}
