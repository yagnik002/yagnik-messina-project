using Rishvi.Modules.Reasons.Models.DTOs;

namespace Rishvi.Modules.Reasons.Models.Mappers;

/// <summary>
/// Represents a mapping profile for Reasons entities.
/// </summary>
public class ReasonsMappingProfile : Profile
{
    public ReasonsMappingProfile()
    {
        CreateMap<ReasonsCreateDto, Reason>()
            .ForMember(
                x => x.ReasonName,
                opt => opt.MapFrom(x => x.Reason));

        CreateMap<ReasonsEditDto, Reason>()
            .ForMember(
                x => x.ReasonName,
                opt => opt.MapFrom(x => x.Reason))
            .ReverseMap();

        CreateMap<Reason, ReasonsGetByIdDto>()
            .ForMember(
                x => x.Reason,
                opt => opt.MapFrom(x => x.ReasonName));
    }
}
