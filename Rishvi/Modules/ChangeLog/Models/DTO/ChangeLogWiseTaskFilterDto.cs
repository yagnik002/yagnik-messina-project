namespace Rishvi.Modules.ChangeLog.Models.DTO;

public class ChangeLogWiseTaskFilterDto : BaseFilterDto
{
    public ChangeLogWiseTaskFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public Guid? ChangeLogId { get; set; }
    public string ChangeLogWiseTaskDescription { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
