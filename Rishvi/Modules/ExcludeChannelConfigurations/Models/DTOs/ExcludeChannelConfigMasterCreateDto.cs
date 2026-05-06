namespace Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;

public class ExcludeChannelConfigMasterCreateDto
{
    public ExcludeChannelConfigMasterCreateDto()
    {
        excludeChannelsConfigDto = new List<ExcludeChannelConfigListDto>();
    }
    public Guid ExcludeChannelConfigMasterId { get; set; }

    public List<ExcludeChannelConfigListDto> excludeChannelsConfigDto { get; set; }

}
