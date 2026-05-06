namespace Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

public class BrandLookupPercentageListDto
{
    public Guid Id { get; set; }
    public Guid BrandId { get; set; }
    public string BrandName { get; set; }
    public decimal Percentage { get; set; }
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
