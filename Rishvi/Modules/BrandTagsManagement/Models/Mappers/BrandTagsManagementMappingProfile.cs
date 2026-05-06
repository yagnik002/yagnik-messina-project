using Rishvi.Modules.BrandTagsManagement.Models.DTOs;

namespace Rishvi.Modules.BrandTagsManagement.Models.Mappers;

/// <summary>
/// Mapping profile for BrandTags
/// </summary>
public class BrandTagsMappingProfile : Profile
{
    public BrandTagsMappingProfile()
    {
        // Create
        CreateMap<BrandTagsCreateDto, BrandTags>();

        // Edit
        CreateMap<BrandTagsEditDto, BrandTags>();

        CreateMap<BrandTags, BrandTagsEditDto>();
    }
}
