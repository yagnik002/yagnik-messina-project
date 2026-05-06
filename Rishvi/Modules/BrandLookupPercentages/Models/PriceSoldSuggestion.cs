namespace Rishvi.Modules.BrandLookupPercentages.Models;

public class PriceSoldSuggestion
{
    public Guid Id { get; set; }
    public string Brand { get; set; }
    public string EbayCategory { get; set; }
    public double AvgPriceSold { get; set; }
    public double AvgPriceRetail { get; set; }
    public double MinPriceSold { get; set; }
    public double MaxPriceSold { get; set; }
    public int Orders { get; set; }
    public int Soldunits { get; set; }
    public double TotalSalesValue { get; set; }
}
