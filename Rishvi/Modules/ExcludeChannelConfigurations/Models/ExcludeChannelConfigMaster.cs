namespace Rishvi.Modules.ExcludeChannelConfigurations.Models;

public class ExcludeChannelConfigMaster : IModificationHistory
{
    public Guid Id { get; set; }
    public string ChannelName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
