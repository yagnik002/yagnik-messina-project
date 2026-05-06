namespace Rishvi.Modules.Tasks.Models;

public class Task : IModificationHistory
{
    public Guid Id { get; set; }
    public string TaskTitle { get; set; }
    public string TaskDescription { get; set; }
    public string Sequence { get; set; }
    public Guid? ParentTaskId { get; set; }
    public Guid CurrentTaskStatusId { get; set; }
    public Guid TaskPriorityId { get; set; }
    public Guid TaskTypeId { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public Task ParentTask { get; set; }
    public TaskStatus CurrentTaskStatus { get; set; }
    public TaskPriority TaskPriority { get; set; }
    public TaskType TaskType { get; set; }
    public AdminUser CreatedBy { get; set; }
    public AdminUser UpdatedBy { get; set; }
}
