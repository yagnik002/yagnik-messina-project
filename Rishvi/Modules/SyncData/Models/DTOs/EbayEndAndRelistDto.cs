namespace Rishvi.Modules.SyncData.Models.DTOs;


public class EbayEndAndRelistDto
{
    public Guid Id { get; set; }
    public string SKU { get; set; }
    public string Title { get; set; }
    public string ReListStatus { get; set; }
    public string EndListStatus { get; set; }
    public DateTime? ReListAt { get; set; }

}

public class EbayEndAndRelistRequestDto : BaseFilterDto
{
    public EbayEndAndRelistRequestDto()
    {
        SortColumn = "ReListAt";
        SortType = "DESC";
    }

    public string SKU { get; set; }
    public string Title { get; set; }
    public DateTime? ReListAt { get; set; }
}
