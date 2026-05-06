namespace Rishvi.Modules.ShopifyPricingDiscounters.Models;

public class ShopifyExceptionList : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid ShopifyPricingDiscounterId { get; set; }
    public ShopifyPricingDiscounter ShopifyPricingDiscounter { get; set; }

    public string Name { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
