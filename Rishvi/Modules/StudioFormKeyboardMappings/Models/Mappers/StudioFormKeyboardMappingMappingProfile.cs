using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Models.Mappers;

public class StudioFormKeyboardMappingMappingProfile : Profile
{
    public StudioFormKeyboardMappingMappingProfile()
    {
        CreateMap<CreateStudioFormKeyboardMappingRequest, StudioFormKeyboardMapping>();
        CreateMap<UpdateStudioFormKeyboardMappingRequest, StudioFormKeyboardMapping>();
        CreateMap<StudioFormKeyboardMapping, StudioFormKeyboardMappingGetByIdDto>();
    }
}
