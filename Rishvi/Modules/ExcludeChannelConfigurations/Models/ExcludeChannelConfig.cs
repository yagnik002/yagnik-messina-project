namespace Rishvi.Modules.ExcludeChannelConfigurations.Models;

public class ExcludeChannelConfig : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid ExcludeChannelConfigMasterId { get; set; }
    public ExcludeChannelConfigMaster ExcludeChannel { get; set; }
    public string ExcludeCharacter { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
