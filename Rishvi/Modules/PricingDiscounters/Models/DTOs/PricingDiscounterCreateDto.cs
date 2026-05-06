namespace Rishvi.Modules.PricingDiscounters.Models.DTOs;

public class PricingDiscounterCreateDto
{
    public decimal ReduceByPercentage { get; set; }
    public decimal IncreaseByPercentage { get; set; }
    public int IncreaseByEveryWeeks { get; set; }
    public decimal BestOfferAcceptPercentage { get; set; }
    public List<ExceptionList> ExceptionList { get; set; }
    public List<PricingData> PricingData { get; set; }
}

public class LinnWorkFile
{
    public decimal StartPrice { get; set; }
    public string CustomLabel { get; set; }
    public decimal MinimumBestOfferPrice { get; set; }
    public decimal BestOfferAutoAcceptPrice { get; set; }
}

public class EbayFile
{
    public string Action { get; set; }
    public string ItemId { get; set; }
    public string SiteId { get; set; }
    public string Currency { get; set; }
    public decimal StartPrice { get; set; }
    public string BuyItNow { get; set; }
    public int Quantity { get; set; }
    public string Relationship { get; set; }
    public string RelationshipDetails { get; set; }
    public string CustomLabel { get; set; }
    public int BestOfferEnabled { get; set; }
    public decimal MinimumBestOfferPrice { get; set; }
    public decimal BestOfferAutoAcceptPrice { get; set; }
}
