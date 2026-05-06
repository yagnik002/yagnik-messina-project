namespace Rishvi.Modules.Tasks.Models.DTO;

public class TaskStatusDto
{
    public Guid Id { get; set; }
    public string TaskStatusName { get; set; }
    public string TaskStatusCssClass { get; set; }
    public string TaskStatusIcon { get; set; }
    public bool IsPending { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsDeployed { get; set; }
    public string CreatedBy { get; set; }

    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
