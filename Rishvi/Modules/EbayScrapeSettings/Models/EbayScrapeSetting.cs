namespace Rishvi.Modules.EbayScrapeSettings.Models;

public class EbayScrapeSetting : IModificationHistory
{
    public Guid Id { get; set; }

    public string ProductSearchText { get; set; }
    public int NoOfRecordsSave { get; set; }
    public bool IsActive { get; set; }
    public int? ScrappingSystemId { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
