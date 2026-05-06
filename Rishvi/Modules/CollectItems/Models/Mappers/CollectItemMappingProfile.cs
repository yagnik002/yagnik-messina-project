using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Models.Mappers;

/// <summary>
/// Represents a mapping profile for CollectItem entities.
/// </summary>
public class CollectItemMappingProfile : Profile
{
    public CollectItemMappingProfile()
    {
        CreateMap<MoveToCollectItemDto, CollectItem>();
    }
}
