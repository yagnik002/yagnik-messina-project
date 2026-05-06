using Rishvi.Modules.Configurations.Models.Configs;
using Rishvi.Modules.Configurations.Services;

namespace Rishvi.Modules.Configurations.Controllers;

/// <summary>
/// Controller for managing configuration site settings.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[Route("admin/configuration/site-settings/api")]
[AuthorizeApiAdminUser]
public class ConfigurationSiteSettingController : BaseController
{
    private readonly IConfigurationSiteSettingService _configurationSiteSettingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationSiteSettingController"/> class.
    /// </summary>
    /// <param name="configurationSiteSettingService">The configuration site setting service.</param>
    public ConfigurationSiteSettingController(
        IConfigurationSiteSettingService configurationSiteSettingService)
    {
        _configurationSiteSettingService = configurationSiteSettingService;
    }

    /// <summary>
    /// Gets the configuration site settings.
    /// </summary>
    /// <returns>The configuration site settings.</returns>
    [HttpGet, Route("")]
    public async Task<IActionResult> Get()
    {
        return Result(await _configurationSiteSettingService.GetAsync());
    }

    /// <summary>
    /// Sets the configuration site settings.
    /// </summary>
    /// <param name="siteSetting">The site setting to be set.</param>
    /// <returns>The result of the set operation.</returns>
    [HttpPost, Route("")]
    public async Task<IActionResult> Post([FromBody] SiteSetting siteSetting)
    {
        return Result(await _configurationSiteSettingService.SetAsync(siteSetting));
    }
}
