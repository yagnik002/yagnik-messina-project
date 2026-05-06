namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class BrandLookupPercentageCreateDto
{
    public Guid BrandId { get; set; }
    public decimal Percentage { get; set; }
}


public class PriceSuggestionImportCreateDto
{
    public string BrandName { get; set; }
    public string Percentage { get; set; }
    public Guid CreatedById { get; set; }
}
