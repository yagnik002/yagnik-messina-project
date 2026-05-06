namespace Rishvi.Modules.ShopifyProductReport.Models.DTOs;

public class ShopifyProcessQueueFilterDto : BaseFilterDto
{
    public ShopifyProcessQueueFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string TaskType { get; set; }
    public string TaskStatus { get; set; }
    public DateTime? FromCreatedAt { get; set; }
    public DateTime? ToCreatedAt { get; set; }
}
