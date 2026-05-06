using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.Models.Mappers;

/// <summary>
/// Represents a mapping profile for ImageEnhancementSetting entities.
/// </summary>
public class ImageProcessingSettingsMappingProfile : Profile
{
    public ImageProcessingSettingsMappingProfile()
    {
        CreateMap<CreateImageProcessingSettingRequest, ImageProcessingSetting>();

        CreateMap<EditImageProcessingSettingRequest, ImageProcessingSetting>();

        CreateMap<ImageProcessingSetting, GetImageProcessingSettingByIdResponse>();

        CreateMap<ImageProcessingSetting, ListImageProcessingSettingsResponse>();
    }
}
