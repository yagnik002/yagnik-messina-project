namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing sync channel.
/// </summary>
public interface ISyncChannelService
{
    Task<Result> SyncChannelDownloadListing();
    Task<Result> SyncChannelLinkedSKU();
}
