using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.BrandLookupPercentages.Models;

public class BrandLookupPercentage : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid BrandId { get; set; }
    public LookUp Brand { get; set; }

    public decimal Percentage { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

}
