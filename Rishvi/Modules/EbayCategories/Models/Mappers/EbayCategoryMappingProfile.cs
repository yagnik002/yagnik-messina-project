using Rishvi.Modules.EbayCategories.Models.DTOs;

namespace Rishvi.Modules.EbayCategories.Models.Mappers;

/// <summary>
/// Represents a mapping profile for the <see cref="EbayCategory"/> entity.
/// </summary>
public class EbayCategoryMappingProfile : Profile
{
    public EbayCategoryMappingProfile()
    {
        // Create
        CreateMap<EbayCategoryCreateDto, EbayCategory>();

        // Edit
        CreateMap<EbayCategoryEditDto, EbayCategory>();

        CreateMap<EbayCategory, EbayCategoryEditDto>();
    }
}
