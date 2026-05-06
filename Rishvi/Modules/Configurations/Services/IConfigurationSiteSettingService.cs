using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Site setting service
/// </summary>
public interface IConfigurationSiteSettingService
{
    Task<SiteSetting> GetAsync();
    
    Task<Result> SetAsync(
        SiteSetting siteSetting);
}
