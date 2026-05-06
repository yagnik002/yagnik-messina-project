namespace Rishvi.Modules.SyncData.Models.DTOs;

public class CretateTemplateRequestDto
{
    public Request request { get; set; }
}

public class PaginationParameters
{
    public int PageNumber { get; set; }
    public int EntriesPerPage { get; set; }
}

public class Parameters
{
    public object SelectedRegions { get; set; }
    public string Token { get; set; }
    public List<string> InventoryItemIds { get; set; }
    public int ChannelId { get; set; }
}

public class Request
{
    public int ChannelType { get; set; }
    public string ChannelName { get; set; }
    public Parameters Parameters { get; set; }
    public PaginationParameters PaginationParameters { get; set; }
    public int ConfiguratorId { get; set; }
}


public class Action
{
    public string Type { get; set; }
    public string Value { get; set; }
}

public class ActiveListingId
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Attributes
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Categories
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class ConfiguratorName
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Description
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Id
{
    public string Type { get; set; }
    public int Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Images
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Info
{
    public Status Status { get; set; }
    public Sku SKU { get; set; }
    public Title Title { get; set; }
    public Id Id { get; set; }
    
}

public class IsShowListing
{
    public string Type { get; set; }
    public bool Value { get; set; }
    public List<object> Errors { get; set; }
}

public class LastModificationTime
{
    public string Type { get; set; }
    public DateTime Value { get; set; }
    public List<object> Errors { get; set; }
}

public class LastUpdateTime
{
    public string Type { get; set; }
    public DateTime Value { get; set; }
    public List<object> Errors { get; set; }
}

public class MetaFields
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}



public class CretateTemplateResponseDto
{
    public List<TemplatesInfo> TemplatesInfo { get; set; }
    public List<int> AllCreatedIds { get; set; }
}

public class Shipping
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Sku
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class Status
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
    public List<object> Messages { get; set; }
}

public class TemplatesInfo
{
    public Info Info { get; set; }
    public string NextSuggestedAction { get; set; }
    public bool IsNextSuggestedActionAllowed { get; set; }
    public bool IsLocked { get; set; }
    public bool IsValid { get; set; }
    public bool IsAllowedToRevise { get; set; }
    public bool IsVariation { get; set; }
    public int Available { get; set; }
    public List<object> ConditionalFaKeys { get; set; }
    public int ConfiguratorId { get; set; }
}

public class Title
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}



public class UrlData
{
}

public class Variations
{
    public string Type { get; set; }
    public string Value { get; set; }
    public List<object> Errors { get; set; }
}

public class EbayParameters
{
    public EbayParameters()
    {
        InventoryItemIds = new List<string>();
    }
    public List<string> InventoryItemIds { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
    public string ConfigId { get; set; }
    public string Token { get; set; }
    public string TemplatesType { get; set; }
}

public class EbayCreateTemplete
{
    public EbayCreateTemplete()
    {
        parameters = new EbayParameters();
    }
    public EbayParameters parameters { get; set; }
}
