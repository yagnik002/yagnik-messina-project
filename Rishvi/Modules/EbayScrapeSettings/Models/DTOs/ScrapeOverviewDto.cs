namespace Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

public class ScrapeOverviewDto
{
    public int today_count { get; set; }
    public int week_count { get; set; }
    public int month_count { get; set; }
}

public class EbayScrapeListFilterDto : BaseFilterDto
{
    public EbayScrapeListFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class EbayScrapeList
{
    public int id { get; set; }
    public string card_id { get; set; }
    public object ebay_id { get; set; }
    public string heading { get; set; }
    public string brand { get; set; }
    public string type { get; set; }
    public string size { get; set; }
    public string size_type { get; set; }
    public string color { get; set; }
    public string department { get; set; }
    public string model { get; set; }
    public string status { get; set; }
    public string price { get; set; }
    public string price_currency { get; set; }
    public string postage { get; set; }
    public string postage_currency { get; set; }
    public string postage_location { get; set; }
    public string seller_info { get; set; }
    public string item_location { get; set; }
    public string category_id { get; set; }
    public string thumbnail { get; set; }
    public string link { get; set; }
    public bool detail_crawled { get; set; }
    public string sold_date { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public int search_query { get; set; }
}

public class EbayScrapeDto
{
    public int count { get; set; }
    public string next { get; set; }
    public object previous { get; set; }
    public List<EbayScrapeList> results { get; set; }
}