namespace Rishvi.Modules.SyncData.Models.DTOs;

public class PriceRetailResponseDto
{
    public bool IsError { get; set; }
    public int TotalResults { get; set; }
    public PriceRetailColumn[] Columns { get; set; }
    public PriceRetailResult[] Results { get; set; }
}

public class PriceRetailColumn
{
    public int Index { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
}

public class PriceRetailResult
{
    public string Brand { get; set; }
    public string EbayCategory { get; set; }
    public double AvgPriceRetail { get; set; }
}
