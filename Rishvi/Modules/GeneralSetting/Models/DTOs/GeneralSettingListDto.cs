namespace Rishvi.Modules.GeneralSetting.Models.DTOs;

public class GeneralSettingListDto
{

    public Guid Id { get; set; }

    public string Key { get; set; }

    public string Value { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

}
