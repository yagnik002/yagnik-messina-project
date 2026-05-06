namespace Rishvi.Modules.ShopifyProductReport.Models.DTOs;

public class ShopifyProcessDataFilterDto : BaseFilterDto
{
    public ShopifyProcessDataFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string ProcessType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
