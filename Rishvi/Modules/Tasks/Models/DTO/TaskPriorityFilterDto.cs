namespace Rishvi.Modules.Tasks.Models.DTO;

public class TaskPriorityFilterDto : BaseFilterDto
{
    public TaskPriorityFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public Guid? Id { get; set; }
    public string TaskPriorityName { get; set; }
    public string TaskPriorityCssClass { get; set; }
    public string TaskPriorityIcon { get; set; }
    public bool IsPending { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsDeployed { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
