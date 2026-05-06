namespace Rishvi.Modules.GeneralSetting.Models.DTOs;

public class GeneralSettingFilterDto : BaseFilterDto
{
    public GeneralSettingFilterDto()
    {
        SortColumn = "Key";
        SortType = "ASC";
    }

    public string Key { get; set; }

    public string Value { get; set; }
}
