using Rishvi.Modules.GeneralSetting.Models.DTOs;

namespace Rishvi.Modules.GeneralSetting.Services;

/// <summary>
/// Service responsible for managing general settings.
/// </summary>
public interface IGeneralSettingsService
{
    Task<Result> ListAsync(
        GeneralSettingFilterDto dto);
    
    Task<Result> EditAsync(
        List<GeneralSettingEditDto> dto);
}
