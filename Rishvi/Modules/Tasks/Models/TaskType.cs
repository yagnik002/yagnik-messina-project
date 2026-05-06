namespace Rishvi.Modules.Tasks.Models;

public class TaskType
{
    public Guid Id { get; set; }
    public string TaskTypeName { get; set; }
    public string TaskTypeCssClass { get; set; }
    public string TaskTypeIcon { get; set; }
    public bool IsPending { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsDeployed { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public AdminUser CreatedBy { get; set; }
    public AdminUser UpdatedBy { get; set; }
}
