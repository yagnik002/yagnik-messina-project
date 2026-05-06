using Newtonsoft.Json.Converters;

namespace Rishvi.Modules.SyncData.Models.DTOs;

[JsonConverter(typeof(StringEnumConverter))]
public enum ProcessTypeEnum
{
    NOTPROCESSED,
    PROCESSED,
    FAILED,
    EXCLUDED
}

public enum ListingTypeEnum
{
    SHOPIFY,
    EBAY
}
