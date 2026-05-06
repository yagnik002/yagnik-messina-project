namespace Rishvi.Modules.BrandLookupPercentages.Models;

public class PriceSuggestorLog : IModificationHistory
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
    public DateTime NextExecutionDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
