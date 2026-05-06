namespace Rishvi.Modules.PricingDiscounters.Models;

public class ExceptionList : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid PricingDiscounterId { get; set; }
    public PricingDiscounter PricingDiscounter { get; set; }

    public string Name { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
