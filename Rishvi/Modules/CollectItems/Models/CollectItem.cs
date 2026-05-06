using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.CollectItems.Models;

public class CollectItem : IModificationHistory
{
    public Guid Id { get; set; }

    public string StudioName { get; set; }

    public string SKU { get; set; }

    public string Reason { get; set; }

    public string BinRack { get; set; }

    // Created By/ Added By
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsCollected { get; set; }

    // Collected By
    public Guid? CollectedById { get; set; }
    public AdminUser? CollectedBy { get; set; }
    public DateTime? CollectedAt { get; set; }

    // Database Form
    public Guid DatabaseFormId { get; set; }
    public DatabaseForm DatabaseForm { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    // Deleted By
    public Guid? DeletedById { get; set; }
    public AdminUser? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
}
