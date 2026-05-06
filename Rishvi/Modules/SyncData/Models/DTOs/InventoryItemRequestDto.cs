namespace Rishvi.Modules.SyncData.Models.DTOs;

public class InventoryItemRequestDto
{
    public View View { get; set; }
    public List<string> stockLocationIds { get; set; }
    public int startIndex { get; set; }
    public int itemsCount { get; set; }
    public bool preloadChilds { get; set; }
    public bool isDownload { get; set; }
}


public class Channel
{
    public string Source { get; set; }
    public string SubSource { get; set; }
    public string SourceVersion { get; set; }
    public string SourceType { get; set; }
    public int Width { get; set; }
    public int ChannelId { get; set; }
    public int ColumnIndex { get; set; }
}

public class Column
{
    public string Id { get; set; }
    public string EditorArg { get; set; }
    public string ColumnName { get; set; }
    public string DisplayName { get; set; }
    public string ExportName { get; set; }
    public string Group { get; set; }
    public string Field { get; set; }
    public string SortDirection { get; set; }
    public int Width { get; set; }
    public int ColumnIndex { get; set; }
    public bool IsEditable { get; set; }
}

public class Filter
{
    public string Condition { get; set; }
    public string ConditionDisplayName { get; set; }
    public string Field { get; set; }
    public string FilterName { get; set; }
    public string Value { get; set; }
    public string DisplayName { get; set; }
    public List<object> FilterNameExact { get; set; }
    [JsonProperty("$$hashKey")]
    public string hashKey { get; set; }
}


public class View
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Mode { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
    public string CountryCode { get; set; }
    public string CountryName { get; set; }
    public string MerchantKey { get; set; }
    public string Listing { get; set; }
    public bool ShowOnlyChanged { get; set; }
    public string IncludeProducts { get; set; }
    public List<Filter> Filters { get; set; }
    public List<Column> Columns { get; set; }
    public List<Channel> Channels { get; set; }
    public bool IsSearchRequired { get; set; }
}

public class ChannelForEbay
{
    public string Source { get; set; }
    public string SubSource { get; set; }
    public string SourceVersion { get; set; }
    public string SourceType { get; set; }
    public int Width { get; set; }
    public int ChannelId { get; set; }
    public int ColumnIndex { get; set; }
}

public class ColumnForEbay
{
    public string ColumnName { get; set; }
    public string DisplayName { get; set; }
    public string ExportName { get; set; }
    public string Group { get; set; }
    public string Field { get; set; }
    public string SortDirection { get; set; }
    public int Width { get; set; }
    public bool IsEditable { get; set; }
    public int ColumnIndex { get; set; }
}

public class FilterForEbay
{
    public string Condition { get; set; }
    public string ConditionDisplayName { get; set; }
    public string Field { get; set; }
    public string FilterName { get; set; }
    public string Value { get; set; }
    public string DisplayName { get; set; }
    public List<object> FilterNameExact { get; set; }

    [JsonProperty("$$hashKey")]
    public string hashKey { get; set; }
}

public class EbayInventoryItemRequestDto
{
    public ViewForEbay view { get; set; }
    public List<string> stockLocationIds { get; set; }
    public int startIndex { get; set; }
    public int itemsCount { get; set; }
    public bool preloadChilds { get; set; }
    public bool isDownload { get; set; }
}

public class ViewForEbay
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
    public string CountryCode { get; set; }
    public string CountryName { get; set; }
    public string Listing { get; set; }
    public bool ShowOnlyChanged { get; set; }
    public string IncludeProducts { get; set; }
    public List<FilterForEbay> Filters { get; set; }
    public List<ColumnForEbay> Columns { get; set; }
    public List<ChannelForEbay> Channels { get; set; }
    public bool IsSearchRequired { get; set; }
    public string MerchantKey { get; set; }
}
