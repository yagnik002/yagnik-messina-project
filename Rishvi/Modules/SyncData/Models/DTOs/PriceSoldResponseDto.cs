namespace Rishvi.Modules.SyncData.Models.DTOs;

public class PriceSoldResponseDto
{
    public bool IsError { get; set; }
    public int TotalResults { get; set; }
    public PriceSoldColumn[] Columns { get; set; }
    public PriceSoldResult[] Results { get; set; }
}

public class PriceSoldColumn
{
    public int Index { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
}

public class PriceSoldResult
{
    public string Brand { get; set; }
    public string EbayCategory { get; set; }

    public double AvgPriceSold { get; set; }
    public double MinPriceSold { get; set; }
    public double MaxPriceSold { get; set; }
    public int Orders { get; set; }
    public int Soldunits { get; set; }
    public double TotalSalesValue { get; set; }
}
