namespace Rishvi.Modules.ShopifyPricingDiscounters.Models.DTOs;

public class ShopifyPricingDiscounterEditDto
{
    public Guid Id { get; set; }
    public decimal ReduceByPercentage { get; set; }
    public decimal IncreaseByPercentage { get; set; }
    public int IncreaseByEveryWeeks { get; set; }
    public decimal BestOfferAcceptPercentage { get; set; }
    public List<ShopifyExceptionList> ExceptionList { get; set; }
    public List<ShopifyPricingData> ShopifyPricingData { get; set; }
    public bool IsActive { get; set; }
}
