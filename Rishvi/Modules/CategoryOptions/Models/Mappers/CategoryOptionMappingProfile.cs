using Rishvi.Modules.CategoryOptions.Models.DTOs;

namespace Rishvi.Modules.CategoryOptions.Models.Mappers;

/// <summary>
/// Mapping profile for CategoryOption
/// </summary>
public class CategoryOptionMappingProfile : Profile
{
    public CategoryOptionMappingProfile()
    {
        // Create
        CreateMap<CategoryOptionCreateDto, CategoryOption>();

        // Edit
        CreateMap<CategoryOptionEditDto, CategoryOption>();

        CreateMap<CategoryOption, CategoryOptionEditDto>();
    }
}
