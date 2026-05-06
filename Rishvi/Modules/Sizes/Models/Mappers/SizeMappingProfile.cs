using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.Models.Mappers;

/// <summary>
/// Mapping profile for Size
/// </summary>
public class SizeMappingProfile : Profile
{
    public SizeMappingProfile()
    {
        // Create
        CreateMap<SizeCreateDto, Size>();

        // Edit
        CreateMap<SizeEditDto, Size>();

        CreateMap<Size, SizeEditDto>();
    }
}
