using Microsoft.EntityFrameworkCore.Metadata.Internal;

using System.ComponentModel.DataAnnotations.Schema;

namespace Rishvi.Modules.PricingDiscounters.Models;

public class PricingData : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid PricingDiscounterId { get; set; }
    public PricingDiscounter PricingDiscounter { get; set; }

    public int AgeOfListingInWeeks { get; set; }

    [Column(TypeName = "decimal(18, 5)")]
    public decimal PricePercentage { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
