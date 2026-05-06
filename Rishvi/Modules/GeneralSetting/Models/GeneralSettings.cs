namespace Rishvi.Modules.GeneralSetting.Models;

public class GeneralSettings : IModificationHistory
{
    public Guid Id { get; set; }

    public string Key { get; set; }

    public string Value { get; set; }

    public bool IsActive { get; set; }

    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
