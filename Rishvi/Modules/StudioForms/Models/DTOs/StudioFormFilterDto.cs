namespace Rishvi.Modules.StudioForms.Models.DTOs;

public class StudioFormFilterDto : BaseFilterDto
{
    public StudioFormFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? StudioId { get; set; }
    public string SKU { get; set; }

    public Guid? UserId { get; set; }
    public DateTime? Date { get; set; }

    public int? Quantity { get; set; }

    public Guid? ConditionId { get; set; }

    public Guid? GenderId { get; set; }

    public Guid? CategoryId { get; set; }
    public Guid? CreatedById { get; set; }
    public bool IsArchive { get; set; }
}
