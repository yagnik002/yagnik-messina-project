using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Models.Mappers;

/// <summary>
/// Mapping profile for FeaturesType.
/// </summary>
public class FeaturesTypeMappingProfile : Profile
{
    public FeaturesTypeMappingProfile()
    {
        // Create
        CreateMap<FeaturesTypeCreateDto, FeaturesType>();

        // Edit
        CreateMap<FeaturesTypeEditDto, FeaturesType>();

        CreateMap<FeaturesType, FeaturesTypeEditDto>();
    }
}
