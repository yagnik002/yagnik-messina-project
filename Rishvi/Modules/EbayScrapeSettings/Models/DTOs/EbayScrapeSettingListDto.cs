namespace Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

public class EbayScrapeSettingListDto
{
    public Guid Id { get; set; }
    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
