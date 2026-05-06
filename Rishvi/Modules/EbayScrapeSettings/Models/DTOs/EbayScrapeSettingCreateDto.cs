namespace Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

public class EbayScrapeSettingCreateDto
{
    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
}

public class EbayScrapeSettingImportCreateDto
{
    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
    public Guid CreatedById { get; set; }
}
