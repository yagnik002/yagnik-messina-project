using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations.Schema;

namespace Rishvi.Modules.ShopifyPricingDiscounters.Models;

public class ShopifyPricingData : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid ShopifyPricingDiscounterId { get; set; }
    public ShopifyPricingDiscounter ShopifyPricingDiscounter { get; set; }

    public int AgeOfListingInWeeks { get; set; }

    [Column(TypeName = "decimal(18, 5)")]
    public decimal PricePercentage { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
