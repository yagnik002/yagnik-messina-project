using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Models.Mappers;

/// <summary>
/// Contains mapping profile for ItemType.
/// </summary>
public class ItemTypeMappingProfile : Profile
{
    public ItemTypeMappingProfile()
    {
        // Create
        CreateMap<ItemTypeCreateDto, ItemType>();

        // Edit
        CreateMap<ItemTypeEditDto, ItemType>();

        CreateMap<ItemType, ItemTypeEditDto>();
    }
}
