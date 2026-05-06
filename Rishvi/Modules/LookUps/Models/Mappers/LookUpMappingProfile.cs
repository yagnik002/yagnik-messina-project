using Rishvi.Modules.LookUps.Models.DTOs;

namespace Rishvi.Modules.LookUps.Models.Mappers;

/// <summary>
/// Mapping profile for LookUp
/// </summary>
public class LookUpMappingProfile : Profile
{
    public LookUpMappingProfile()
    {
        // Create
        CreateMap<LookUpCreateDto, LookUp>();

        // Edit
        CreateMap<LookUpEditDto, LookUp>();

        //Edit delete
        CreateMap<LookUpEditDeleteDto, LookUp>();

        CreateMap<LookUp, LookUpEditDto>();
    }
}
