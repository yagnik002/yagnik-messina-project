using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Represents a service for managing mail settings
/// </summary>
public interface IConfigurationMailSettingService
{
    Task<MailSetting> GetAsync();
    
    Task<Result> SetAsync(
        MailSetting siteSetting);
}
