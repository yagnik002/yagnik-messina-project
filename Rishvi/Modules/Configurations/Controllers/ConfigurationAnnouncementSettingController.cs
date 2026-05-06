using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.Modules.Configurations.Controllers;

/// <summary>
/// Controller for managing configuration announcement settings.
/// </summary>
[Route("configuration/announcement-settings/api")]
[AuthorizeApiAdminUser]
public class ConfigurationAnnouncementSettingController : BaseController
{
    private readonly IConfigurationAnnouncementSettingService _configurationAnnouncementSettingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationAnnouncementSettingController"/> class.
    /// </summary>
    /// <param name="configurationAnnouncementSettingService">The configuration announcement setting service.</param>
    public ConfigurationAnnouncementSettingController(
        IConfigurationAnnouncementSettingService configurationAnnouncementSettingService)
    {
        _configurationAnnouncementSettingService = configurationAnnouncementSettingService;
    }

    /// <summary>
    /// Gets the configuration announcement settings.
    /// </summary>
    /// <returns>The configuration announcement settings.</returns>
    [HttpGet, Route("")]
    public async Task<IActionResult> Get()
    {
        return Result(await _configurationAnnouncementSettingService.GetAsync());
    }

    /// <summary>
    /// Sets the configuration announcement settings.
    /// </summary>
    /// <param name="announcementSetting">The announcement setting to set.</param>
    /// <returns>The result of the set operation.</returns>
    [HttpPost, Route("")]
    public async Task<IActionResult> Post([FromBody] AnnouncementSetting announcementSetting)
    {
        return Result(await _configurationAnnouncementSettingService.SetAsync(announcementSetting));
    }
}
