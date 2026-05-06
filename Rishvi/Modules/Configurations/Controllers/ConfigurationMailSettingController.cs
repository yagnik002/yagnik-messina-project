using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.Modules.Configurations.Controllers;

/// <summary>
/// Controller for managing configuration mail settings.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[Route("admin/configuration/mail-settings/api")]
[AuthorizeApiAdminUser]
public class ConfigurationMailSettingController : BaseController
{
    private readonly IConfigurationMailSettingService _configurationMailSettingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationMailSettingController"/> class.
    /// </summary>
    /// <param name="configurationMailSettingService">The configuration mail setting service.</param>
    public ConfigurationMailSettingController(
        IConfigurationMailSettingService configurationMailSettingService)
    {
        _configurationMailSettingService = configurationMailSettingService;
    }

    /// <summary>
    /// Gets the configuration mail settings.
    /// </summary>
    /// <returns>The configuration mail settings.</returns>
    [HttpGet, Route("")]
    public async Task<IActionResult> Get()
    {
        return Result(await _configurationMailSettingService.GetAsync());
    }

    /// <summary>
    /// Sets the configuration mail settings.
    /// </summary>
    /// <param name="mailSetting">The mail setting to configure.</param>
    /// <returns>The result of the set operation.</returns>
    [HttpPost, Route("")]
    public async Task<IActionResult> Post([FromBody] MailSetting mailSetting)
    {
        return Result(await _configurationMailSettingService.SetAsync(mailSetting));
    }
}
