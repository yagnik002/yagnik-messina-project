namespace Rishvi.Modules.SyncData.Models;

public class EbayPriceUpdate : IModificationHistory
{
    public Guid Id { get; set; }
    
    public string EbayItemId { get; set; }
    public string Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
