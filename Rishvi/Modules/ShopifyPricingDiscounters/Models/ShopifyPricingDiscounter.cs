namespace Rishvi.Modules.ShopifyPricingDiscounters.Models;

public class ShopifyPricingDiscounter : IModificationHistory
{
    public Guid Id { get; set; }

    public decimal ReduceByPercentage { get; set; }
    public decimal IncreaseByPercentage { get; set; }
    public int IncreaseByEveryWeeks { get; set; }
    public decimal BestOfferAcceptPercentage { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
