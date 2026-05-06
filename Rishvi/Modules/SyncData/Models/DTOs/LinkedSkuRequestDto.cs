namespace Rishvi.Modules.SyncData.Models.DTOs;

public class LinkedSkuRequestDto
{
    public ChannelOptions channelOptions { get; set; }
    public string processId { get; set; }
}
public class ChannelOptions
{
    public int ChannelId { get; set; }
    public string Keyword { get; set; }
    public int Page { get; set; }
    public bool ShowLinked { get; set; }
    public int ShowOnPage { get; set; }
    public int LinkAllBatchSize { get; set; }
    public bool ShowUnlinked { get; set; }
    public string Source { get; set; }
    public string SubSource { get; set; }
    public bool IsMultiLocation { get; set; }
}
