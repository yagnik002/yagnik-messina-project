namespace Rishvi.Modules.Tasks.Models.DTO;

public class TaskStatusFilterDto : BaseFilterDto
{
    public TaskStatusFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public string TaskStatusName { get; set; }
    public string TaskStatusCssClass { get; set; }
    public string TaskStatusIcon { get; set; }
    public bool IsPending { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsDeployed { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
