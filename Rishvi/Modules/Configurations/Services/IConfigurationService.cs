using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Represents a service for managing configurations
/// </summary>
public interface IConfigurationService
{
    Task<MailSetting> MailSettingAsync();
    Task<SiteSetting> SiteSettingAsync();
}
