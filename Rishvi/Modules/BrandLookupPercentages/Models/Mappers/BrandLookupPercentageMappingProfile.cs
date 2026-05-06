using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Models.Mappers;

/// <summary>
/// Mapping profile for BrandLookupPercentage
/// </summary>
public class BrandLookupPercentageMappingProfile : Profile
{
    public BrandLookupPercentageMappingProfile()
    {
        // Create
        CreateMap<BrandLookupPercentageCreateDto, BrandLookupPercentage>();

        // Edit
        CreateMap<BrandLookupPercentageEditDto, BrandLookupPercentage>();

        CreateMap<BrandLookupPercentage, BrandLookupPercentageEditDto>();
    }
}
