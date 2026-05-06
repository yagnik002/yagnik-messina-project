namespace Rishvi.Modules.ChangeLog.Models.DTO;

public class ChangeLogFilterDto : BaseFilterDto
{
    public ChangeLogFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public Guid? VersionId { get; set; }
    public string ChangeLogDescription { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? PublishedById { get; set; }
    public DateTime? PublishedAt { get; set; }
}
