using Rishvi.Modules.Configurations.CacheManagers;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Represents a service for managing configurations
/// </summary>
public class ConfigurationService : IConfigurationService
{
    private readonly IRepository<Configuration> _configurationRepository;

    public ConfigurationService(
        IRepository<Configuration> configurationRepository
        )
    {
        _configurationRepository = configurationRepository;
    }

    /// <summary>
    /// Get mail settings
    /// </summary>
    /// <returns></returns>
    public async Task<MailSetting> MailSettingAsync()
    {
        return await ByConfigurationTypeAsync<MailSetting>(ConfigurationType.MailSetting);
    }

    /// <summary>
    /// Get site settings
    /// </summary>
    /// <returns></returns>
    public async Task<SiteSetting> SiteSettingAsync()
    {
        return await ByConfigurationTypeAsync<SiteSetting>(ConfigurationType.SiteSetting);
    }

    /// <summary>
    /// Get configuration by configuration type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="configurationType"></param>
    /// <returns></returns>
    public async Task<T> ByConfigurationTypeAsync<T>(ConfigurationType configurationType)
    {
        var query = await _configurationRepository
            .AsNoTracking()
            .FromCacheAsync(ConfigurationCacheManager.Name);

        var value = query.FirstOrDefault(t => t.ConfigurationType == configurationType)?.Value;

        return JsonConvert.DeserializeObject<T>(value);
    }
}
