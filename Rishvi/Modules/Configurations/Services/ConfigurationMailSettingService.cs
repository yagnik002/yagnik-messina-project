using Rishvi.Modules.Configurations.CacheManagers;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Validators;

namespace Rishvi.Modules.Configurations.Services;

/// Represents a service for managing mail settings
/// </summary>
public class ConfigurationMailSettingService : IConfigurationMailSettingService
{
    private readonly IRepository<Configuration> _configurationRepository;
    private readonly ConfigurationMailSettingValidator _validator;
    private readonly IUnitOfWork _unitOfWork;

    public ConfigurationMailSettingService(
        IRepository<Configuration> configurationRepository,
        ConfigurationMailSettingValidator validator,
        IUnitOfWork unitOfWork)
    {
        _configurationRepository = configurationRepository;
        _validator = validator;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get mail settings
    /// </summary>
    /// <returns></returns>
    public async Task<MailSetting> GetAsync()
    {
        return await ByConfigurationTypeAsync<MailSetting>(ConfigurationType.MailSetting);
    }

    /// <summary>
    /// Set mail settings
    /// </summary>
    /// <param name="siteSetting"></param>
    /// <returns></returns>
    public async Task<Result> SetAsync(MailSetting siteSetting)
    {
        var mailSetting = siteSetting ?? new MailSetting();

        var result = await _validator.ValidateResultAsync(mailSetting);
        if (!result.Success)
        {
            return result;
        }

        var entity = await _configurationRepository
            .AsNoTracking()
            .FirstAsync(s => s.ConfigurationType == ConfigurationType.MailSetting);

        entity.Value = JsonConvert.SerializeObject(mailSetting);

        await _configurationRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        ConfigurationCacheManager.ClearCache();

        return await result
            .SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Get mail settings by configuration type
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
