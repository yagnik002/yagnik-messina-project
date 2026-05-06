namespace Rishvi.Modules.PricingDiscounters.Models.DTOs;

public class PricingDiscounterEditDto
{
    public Guid Id { get; set; }
    public decimal ReduceByPercentage { get; set; }
    public decimal IncreaseByPercentage { get; set; }
    public int IncreaseByEveryWeeks { get; set; }
    public decimal BestOfferAcceptPercentage { get; set; }
    public List<ExceptionList> ExceptionList { get; set; }
    public List<PricingData> PricingData { get; set; }
    public bool IsActive { get; set; }
}
