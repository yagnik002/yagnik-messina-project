namespace Rishvi.Modules.SyncData.Models.DTOs;


public class Attribute
{
    public Attribute()
    {
        ValidValues = new List<object>();
    }
    public string AttrName { get; set; }
    public string Value { get; set; }
    public bool IsUserDefined { get; set; }
    public bool IsRequired { get; set; }
    public List<object> ValidValues { get; set; }
}

public class Category
{
    public bool IsDefault { get; set; }
    public bool LotSizeDisabled { get; set; }
    public string CategoryId { get; set; }
    public string CategoryName { get; set; }
}

public class EbayListingResponseDto
{
    public EbayListingResponseDto()
    {
        ListingIds = new List<object>();
        Variations = new List<object>();
        VariationsPositions = new List<object>();
        OldVariations = new List<object>();
        OldVariationSpecifics = new List<object>();
        MultipleIdentifiers = new List<object>();
        Price = new Price();
        Attributes = new List<Attribute>();
        Pictures = new List<Picture>();
        Categories = new List<Category>();
        StoreCategories = new List<StoreCategory>();

    }
    public bool IsCreatedWithMappingTool { get; set; }
    public string TemplateId { get; set; }
    public string InventoryItemId { get; set; }
    public string ConfigId { get; set; }
    public string ConfigName { get; set; }
    public List<object> ListingIds { get; set; }
    public string SKU { get; set; }
    public string StartTime { get; set; }
    public string AccountId { get; set; }
    public string Barcode { get; set; }
    public List<object> MultipleIdentifiers { get; set; }
    public Price Price { get; set; }
    public int AvailableQuantity { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCatalogMatch { get; set; }

    public bool UseNewApi { get; set; }
    public List<Attribute> Attributes { get; set; }
    public List<Picture> Pictures { get; set; }
    public List<Category> Categories { get; set; }
    public List<StoreCategory> StoreCategories { get; set; }
    public bool DontUseVariationPictures { get; set; }
    public List<object> Variations { get; set; }
    public List<object> VariationsPositions { get; set; }
    public List<object> OldVariations { get; set; }
    public List<object> OldVariationSpecifics { get; set; }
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
    public bool IsMigratedToNewApi { get; set; }
}

public class Picture
{
    public string URL { get; set; }
    public bool IsEnabled { get; set; }
}

public class Price
{
    public double StartPrice { get; set; }
    public double ReservePrice { get; set; }
    public double BINPrice { get; set; }
    public double AutoAccept { get; set; }
    public double AutoDecline { get; set; }
    public double OriginalRetailPrice { get; set; }
}

public class EbayListingResponseDtoRoot
{
    public EbayListingResponseDtoRoot()
    {
        Items = new List<EbayListingResponseDto>();
    }
    public List<EbayListingResponseDto> Items { get; set; }
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int EntriesPerPage { get; set; }
}

public class StoreCategory
{
    public bool IsDefault { get; set; }
    public bool LotSizeDisabled { get; set; }
    public string CategoryId { get; set; }
    public string CategoryName { get; set; }
}
