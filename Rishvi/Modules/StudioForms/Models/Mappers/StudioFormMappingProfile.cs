using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Models.Mappers;

/// <summary>
/// Mapping profile for StudioForm
/// </summary>
public class StudioFormMappingProfile : Profile
{
    public StudioFormMappingProfile()
    {
        // Create
        CreateMap<StudioFormCreateDto, StudioForm>();

        // Edit
        CreateMap<StudioFormEditDto, StudioForm>();

        CreateMap<StudioForm, StudioFormEditDto>();

        CreateMap<StudioInUseListDto, StudioInUse>();

        CreateMap<StudioForm, GetStudioFormIdDto>();

        CreateMap<StudioForm, GetStudioFormUserIdStudioIdAndDateDto>()
            .ForMember(x => x.Date,
                x => x.MapFrom(y => y.CreatedAt));

    }
}
