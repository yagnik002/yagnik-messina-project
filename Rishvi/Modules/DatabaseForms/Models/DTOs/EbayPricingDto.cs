namespace Rishvi.Modules.DatabaseForms.Models.DTOs;

public class EbayPricingDto
{
    public decimal AvgPrice { get; set; }

    public decimal MedianPrice { get; set; }

    public decimal LowRange { get; set; }

    public decimal HighRange { get; set; }

    public int WeeklyItemCount { get; set; }

    public int TotalItemCount { get; set; }
}
