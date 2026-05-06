using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.Services;

public interface IImageProcessingSettingsService
{
    Task<Result> ListAsync(
        FilterImageProcessingSettingsRequest dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> CreateAsync(
        CreateImageProcessingSettingRequest dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        EditImageProcessingSettingRequest dto);

    Task<Result> DeleteAsync(
        IdsDto dto);
}
