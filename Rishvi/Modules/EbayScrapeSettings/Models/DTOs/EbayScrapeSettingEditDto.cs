namespace Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

public class EbayScrapeSettingEditDto
{
    public Guid Id { get; set; }
    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
    public bool IsActive { get; set; }
}
