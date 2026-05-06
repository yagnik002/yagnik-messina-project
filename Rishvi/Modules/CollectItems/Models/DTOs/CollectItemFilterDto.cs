namespace Rishvi.Modules.CollectItems.Models.DTOs;

public class CollectItemFilterDto : BaseFilterDto
{
    public CollectItemFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string SKU { get; set; }

    public string StudioName { get; set; }

    public Guid? CreatedById { get; set; }

    public Guid? CollectedById { get; set; }

    public DateTime? FromCollectedAt { get; set; }
    public DateTime? ToCollectedAt { get; set; }
}
