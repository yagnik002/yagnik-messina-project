namespace Rishvi.Modules.ExcludeChannelConfigurations.Models.DTOs;

public class ExcludeChannelConfigMasterListDto
{
    public Guid Id { get; set; }
    public string ChannelName { get; set; }
}

public class ExcludeChannelConfigListDto
{
    public string ExcludeCharacter { get; set; }

    public bool IsActive { get; set; }
}

public class ExcludeChannelConfigsListDto
{
    public string ExcludeCharacter { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
