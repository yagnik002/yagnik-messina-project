using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.Models.Mappers;

/// <summary>
/// Contains mapping profile for Tiktok.
/// </summary>
public class TiktokMappingProfile : Profile
{
    public TiktokMappingProfile()
    {
        // Create
        CreateMap<TiktokCreateDto, TiktokCategory>();

        // Edit
        CreateMap<TiktokEditDto, TiktokCategory>();

        CreateMap<TiktokCategory, TiktokEditDto>();
    }
}
