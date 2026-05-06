using Rishvi.Modules.SyncData.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Models;

public class ShopifyAndEbayListing
{
    public Guid Id { get; set; }
    public int ItemID { get; set; }
    public string SKU { get; set; }
    public string Title { get; set; }
    public ProcessTypeEnum ShopifyStatus { get; set; }
    public ProcessTypeEnum EbayStatus { get; set; }
    public int Quantity { get; set; }
    public string ShopifyErrorMsg { get; set; }
    public string EbayErrorMsg { get; set; }

    public DateTime? ShopifyCreatedAt { get; set; }
    public DateTime? EbayCreatedAt { get; set; }
    public bool? IsEbayCreateTemplate { get; set; }
    public bool? IsShopifyCreateTemplate { get; set; }
}
