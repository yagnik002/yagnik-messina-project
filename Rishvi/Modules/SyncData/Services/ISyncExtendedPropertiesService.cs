using Hangfire.Server;

namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing extended properties.
/// </summary>
public interface ISyncExtendedPropertiesService
{
    Task<Result> SyncData(
        PerformContext context);
}
