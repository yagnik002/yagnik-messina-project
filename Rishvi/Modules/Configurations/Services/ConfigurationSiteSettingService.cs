using Rishvi.Modules.Configurations.CacheManagers;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Validators;

namespace Rishvi.Modules.Configurations.Services;

/// <summary>
/// Site setting service
/// </summary>
public class ConfigurationSiteSettingService : IConfigurationSiteSettingService
{
    private readonly IRepository<Configuration> _configurationRepository;
    private readonly ConfigurationSiteSettingValidator _validator;
    private readonly IUnitOfWork _unitOfWork;

    public ConfigurationSiteSettingService(
        IRepository<Configuration> configurationRepository,
        ConfigurationSiteSettingValidator validator,
        IUnitOfWork unitOfWork)
    {
        _configurationRepository = configurationRepository;
        _validator = validator;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get site settings
    /// </summary>
    /// <returns></returns>
    public async Task<SiteSetting> GetAsync()
    {
        return await ByConfigurationTypeAsync<SiteSetting>(ConfigurationType.SiteSetting);
    }

    /// <summary>
    /// Set site settings
    /// </summary>
    /// <param name="siteSetting"></param>
    /// <returns></returns>
    public async Task<Result> SetAsync(SiteSetting siteSetting)
    {
        var instance = siteSetting ?? new SiteSetting();

        var result = await _validator
            .ValidateResultAsync(instance);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _configurationRepository
            .AsNoTracking()
            .FirstAsync(s => s.ConfigurationType == ConfigurationType.SiteSetting);

        entity.Value = JsonConvert.SerializeObject(instance);

        await _configurationRepository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();
        ConfigurationCacheManager.ClearCache();

        return await result.SetSuccessAsync(Messages.RecordSaved);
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
