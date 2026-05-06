using Rishvi.Modules.GeneralSetting.Data.Permissions;
using Rishvi.Modules.GeneralSetting.Models.DTOs;
using Rishvi.Modules.GeneralSetting.Services;

namespace Rishvi.Modules.GeneralSetting.Api;

/// <summary>
/// Controller for managing general settings.
/// </summary>
[Route("api/generalsettings")]
public class GeneralSettingController : BaseController
{
    private readonly IGeneralSettingsService _generalSettingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="GeneralSettingController"/> class.
    /// </summary>
    /// <param name="generalSettingService">The general settings service.</param>
    public GeneralSettingController(
        IGeneralSettingsService generalSettingService)
    {
        _generalSettingService = generalSettingService;
    }

    /// <summary>
    /// Gets a list of general settings based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of general settings.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [GeneralSettingPermission.List])]
    public async Task<IActionResult> Get([FromQuery] GeneralSettingFilterDto dto)
    {
        return Result(await _generalSettingService.ListAsync(dto));
    }

    /// <summary>
    /// Updates existing general settings.
    /// </summary>
    /// <param name="dto">The list of general settings data transfer objects.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [GeneralSettingPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] List<GeneralSettingEditDto> dto)
    {
        return Result(await _generalSettingService.EditAsync(dto));
    }
}
