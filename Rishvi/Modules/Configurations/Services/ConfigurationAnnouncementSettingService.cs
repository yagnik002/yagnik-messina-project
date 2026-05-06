using Rishvi.Modules.Configurations.CacheManagers;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Validators;

using static ICSharpCode.SharpZipLib.Zip.ZipEntryFactory;

namespace Rishvi.Modules.Configurations.Services;


/// <summary>
/// Service for managing announcement settings
/// </summary>
public class ConfigurationAnnouncementSettingService : IConfigurationAnnouncementSettingService
{
    private readonly IRepository<Configuration> _configurationRepository;
    private readonly ConfigurationAnnouncementSettingValidator _validator;
    private readonly IUnitOfWork _unitOfWork;

    public ConfigurationAnnouncementSettingService(
        IRepository<Configuration> configurationRepository,
        ConfigurationAnnouncementSettingValidator validator,
        IUnitOfWork unitOfWork)
    {
        _configurationRepository = configurationRepository;
        _validator = validator;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Get announcement settings
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAsync()
    {
        var result = _configurationRepository
            .AsNoTracking()
            .FirstOrDefault(f => f.ConfigurationType == ConfigurationType.Announcement);

        var announcement = JsonConvert.DeserializeObject<AnnouncementSetting>(result.Value);

        return await new Result()
            .SetDataAsync(announcement);
    }

    /// <summary>
    /// Set announcement settings
    /// </summary>
    /// <param name="siteSetting"></param>
    /// <returns></returns>
    public async Task<Result> SetAsync(AnnouncementSetting siteSetting)
    {
        var announcementSetting = siteSetting ?? new AnnouncementSetting();

        var result = await _validator
            .ValidateResultAsync(announcementSetting);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _configurationRepository
            .AsNoTracking()
            .FirstAsync(s => s.ConfigurationType == ConfigurationType.Announcement);

        entity.Value = JsonConvert.SerializeObject(announcementSetting);

        await _configurationRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        ConfigurationCacheManager.ClearCache();

        return await result
            .SetSuccessAsync(Messages.RecordSaved);
    }
}
