using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Models.Mappers;

/// <summary>
/// Contains mapping profile for FabricsFitsType.
/// </summary>
public class FabricsFitsTypeMappingProfile : Profile
{
    public FabricsFitsTypeMappingProfile()
    {
        // Create
        CreateMap<FabricsFitsTypeCreateDto, FabricsFitsType>();

        // Edit
        CreateMap<FabricsFitsTypeEditDto, FabricsFitsType>();

        CreateMap<FabricsFitsType, FabricsFitsTypeEditDto>();
    }
}
