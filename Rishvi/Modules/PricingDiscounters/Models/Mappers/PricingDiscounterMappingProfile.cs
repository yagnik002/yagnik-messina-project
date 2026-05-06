using Rishvi.Modules.PricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.PricingDiscounters.Models.Mappers;

/// <summary>
/// Mapping profile for PricingDiscounters.
/// </summary>
public class PricingDiscounterMappingProfile : Profile
{
    public PricingDiscounterMappingProfile()
    {
        // Create
        CreateMap<PricingDiscounterCreateDto, PricingDiscounter>();

        // Edit
        CreateMap<PricingDiscounterEditDto, PricingDiscounter>();

        CreateMap<PricingDiscounter, PricingDiscounterEditDto>();
    }
}
