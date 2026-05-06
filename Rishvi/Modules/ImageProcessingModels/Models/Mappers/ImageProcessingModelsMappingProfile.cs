using Rishvi.Modules.ImageProcessingModels.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.Models.Mappers;

/// <summary>
/// Represents a mapping profile for ImageProcessingModels entities.
/// </summary>
public class ImageProcessingModelsMappingProfile : Profile
{
    public ImageProcessingModelsMappingProfile()
    {
        CreateMap<CreateImageProcessingModelRequest, ImageProcessingModel>();

        CreateMap<EditImageProcessingModelRequest, ImageProcessingModel>();

        CreateMap<ImageProcessingModel, GetImageProcessingModelByIdResponse>();

        CreateMap<ImageProcessingModel, ListImageProcessingModelResponse>();

        CreateMap<ImageProcessingModel, GetImageProcessingModelsForDropDownResponse>();
    }
}
