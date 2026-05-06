namespace Rishvi.Modules.SyncData.Models.DTOs;

public class DownloadListingRequestDto
{
    public int channelId { get; set; }
    public string source { get; set; }
    public string propertyName { get; set; }
    public string functionName { get; set; }
}
