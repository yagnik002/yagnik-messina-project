namespace Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

public class EbayScrapeSettingFilterDto : BaseFilterDto
{
    public EbayScrapeSettingFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
    public Guid? CreatedById { get; set; }
}
