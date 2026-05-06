using Rishvi.Modules.TiktokConfiguration.Models.DTOs;

namespace Rishvi.Modules.TiktokConfiguration.Models.Mappers;

/// <summary>
/// Contains mapping profile for TiktokConfiguration.
/// </summary>
public class TiktokConfigurationMappingProfile : Profile
{
    public TiktokConfigurationMappingProfile()
    {
        // Create
        CreateMap<TiktokConfigurationCreateDto, TiktokConfiguration>();

        // Edit
        CreateMap<TiktokConfigurationEditDto, TiktokConfiguration>();
    }
}
