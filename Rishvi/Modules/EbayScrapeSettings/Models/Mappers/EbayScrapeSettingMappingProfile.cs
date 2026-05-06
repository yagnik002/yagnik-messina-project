using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.Models.Mappers;

/// <summary>
/// Represents a mapping profile for the <see cref="EbayScrapeSetting"/> entity.
/// </summary>
public class EbayScrapeSettingMappingProfile : Profile
{
    public EbayScrapeSettingMappingProfile()
    {
        // Create
        CreateMap<EbayScrapeSettingCreateDto, EbayScrapeSetting>();

        // Edit
        CreateMap<EbayScrapeSettingEditDto, EbayScrapeSetting>();

        CreateMap<EbayScrapeSetting, EbayScrapeSettingEditDto>();
    }
}
