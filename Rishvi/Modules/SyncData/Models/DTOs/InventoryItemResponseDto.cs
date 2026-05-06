namespace Rishvi.Modules.SyncData.Models.DTOs;

public class InventoryItemResponseDto
{
    public List<InventoryItem> Items { get; set; }
    public int TotalItems { get; set; }
    public int StartIndex { get; set; }
    public string Token { get; set; }
}

public class InventoryItem
{
    public string Id { get; set; }
    public int IntId { get; set; }
    public string SKU { get; set; }
    public string Title { get; set; }
    public double RetailPrice { get; set; }
    public int Available { get; set; }
    public string Category { get; set; }
    public string Image { get; set; }
    public DateTime CreatedDate { get; set; }
    public Channels Channels { get; set; }
}

public class ShopifyWwwMessinahembryCom
{
    public int LinksCount { get; set; }
    public int FilteredListingCount { get; set; }
    public List<Template> Templates { get; set; }
    public List<object> Changes { get; set; }
    public bool ContainsChanges { get; set; }
    public bool ContainsRecommendations { get; set; }
}


public class Template
{
    public bool IsErrorMsg { get; set; }
    public string Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public string InventoryItemId { get; set; }
    public int InventoryItemIntId { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
    public int ChannelId { get; set; }
    public string CombinedSource { get; set; }
    public bool IsRecommendation { get; set; }
}

public class Channels
{
    //TODO for Ebay
    public ShopifyWwwMessinahembryCom EBAY1 { get; set; }

    [JsonProperty("Shopify:www.messinahembry.com")]
    public ShopifyWwwMessinahembryCom Shopifywwwmessinahembrycom { get; set; }
}
