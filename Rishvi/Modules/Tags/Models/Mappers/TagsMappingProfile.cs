using Rishvi.Modules.Tags.Models.DTOs;

namespace Rishvi.Modules.Tags.Models.Mappers;

/// <summary>
/// Tags Mapping Profile
/// </summary>
public class TagsMappingProfile : Profile
{
    public TagsMappingProfile()
    {
        // Create
        CreateMap<TagsCreateDto, Rishvi.Modules.Tags.Models.Tags>();

        // Edit
        CreateMap<TagsEditDto, Rishvi.Modules.Tags.Models.Tags>();

        CreateMap<Rishvi.Modules.Tags.Models.Tags, TagsEditDto>();
    }
}
