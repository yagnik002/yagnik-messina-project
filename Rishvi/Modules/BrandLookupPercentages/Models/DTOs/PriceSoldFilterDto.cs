namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class PriceSoldFilterDto
{
    public Guid BrandId { get; set; }
    public Guid EbayCategoryId { get; set; }
}

public class AvgSoldPriceDto
{
    public decimal AvgSoldPrice { get; set; }
    public decimal AvgRetailPrice { get; set; }
    public decimal RecommendedPrice { get; set; }
}
