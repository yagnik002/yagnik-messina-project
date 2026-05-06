using Rishvi.Modules.DescriptionLabels.Models.DTOs;

namespace Rishvi.Modules.DescriptionLabels.Models.Mappers;

/// <summary>
/// Represents a mapping profile for the <see cref="DescriptionLabel"/> entity.
/// </summary>
public class DescriptionLabelMappingProfile : Profile
{
    public DescriptionLabelMappingProfile()
    {
        // Create
        CreateMap<DescriptionLabelCreateDto, DescriptionLabel>();

        // Edit
        CreateMap<DescriptionLabelEditDto, DescriptionLabel>();

        CreateMap<DescriptionLabel, DescriptionLabelEditDto>();
    }
}
