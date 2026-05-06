using Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Models.Mappers;

/// <summary>
/// Mapping profile for ShopifyPricingDiscounter
/// </summary>
public class ShopifyPricingDiscounterMappingProfile : Profile
{
    public ShopifyPricingDiscounterMappingProfile()
    {
        // Create
        CreateMap<ShopifyPricingDiscounterCreateDto, ShopifyPricingDiscounter>();

        // Edit
        CreateMap<ShopifyPricingDiscounterEditDto, ShopifyPricingDiscounter>();

        CreateMap<ShopifyPricingDiscounter, ShopifyPricingDiscounterEditDto>();
    }
}
