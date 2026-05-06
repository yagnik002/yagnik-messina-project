namespace Rishvi.Modules.SyncData.Models;

public class ArchivedProducts
{
    public Guid Id { get; set; }

    public string StockItemId { get; set; }

    public string ItemNumber { get; set; }

    public string ItemTitle { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? SyncedAt { get; set; }

    public bool IsSynced { get; set; }
}
