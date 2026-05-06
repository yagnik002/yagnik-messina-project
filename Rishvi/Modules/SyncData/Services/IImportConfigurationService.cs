namespace Rishvi.Modules.SyncData.Services;

/// <summary>
/// Service responsible for managing import configuration.
/// </summary>
public interface IImportConfigurationService
{
    Task<Result> GetImportConfiguration();
}
