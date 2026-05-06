namespace Rishvi.Modules.SyncData.Models;

public class EbayTemplates
{
    public Guid Id { get; set; }
    public bool IsCreatedWithMappingTool { get; set; }
    public string TemplateId { get; set; }
    public string InventoryItemId { get; set; }
    public string ConfigId { get; set; }
    public string ConfigName { get; set; }
    public string ListingIds { get; set; }
    public string SKU { get; set; }
    public string StartTime { get; set; }
    public string AccountId { get; set; }
    public string Barcode { get; set; }
    public double StartPrice { get; set; }
    public double ReservePrice { get; set; }
    public double BINPrice { get; set; }
    public double AutoAccept { get; set; }
    public double AutoDecline { get; set; }
    public double OriginalRetailPrice { get; set; }
    public int AvailableQuantity { get; set; }
    public string Title { get; set; }
    public bool IsCatalogMatch { get; set; }
    public bool DontUseVariationPictures { get; set; }
    public bool IsProductConfirmationRequired { get; set; }
    public string Status { get; set; }
    public string ePID { get; set; }
    public string ErrorMessage { get; set; }
    public int Adjustments { get; set; }
    public bool IsPendingRelist { get; set; }
    public bool IsReadOnly { get; set; }
    public bool IsVirtualTemplate { get; set; }
    public bool UseSuggestedCategory { get; set; }
    public bool AllowCategoryChange { get; set; }
    public bool IsRecommendation { get; set; }
    public bool UseNewApi { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsRelist { get; set; }

    public string EndListStatus { get; set; }
    public string ReListStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime? ReListAt { get; set; }

}
