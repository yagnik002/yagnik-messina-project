namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class BrandLookupPercentageEditDto
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public decimal Percentage { get; set; }
}
