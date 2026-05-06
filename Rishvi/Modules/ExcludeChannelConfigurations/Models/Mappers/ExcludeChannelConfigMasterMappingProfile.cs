using Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;

namespace Rishvi.Modules.ExcludeChannelConfigurations.Models.Mappers;

/// <summary>
/// Represents a mapping profile for ExcludeChannelConfigMaster entities.
/// </summary>
public class ExcludeChannelConfigMasterMappingProfile : Profile
{
    public ExcludeChannelConfigMasterMappingProfile()
    {
        // Create
        CreateMap<ExcludeChannelConfigMasterCreateDto, ExcludeChannelConfigMaster>();
    }
}
