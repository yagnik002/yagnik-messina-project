using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Service for managing announcement settings
/// </summary>
public interface IConfigurationAnnouncementSettingService
{
    Task<Result> GetAsync();
    
    Task<Result> SetAsync(
        AnnouncementSetting siteSetting);
}
