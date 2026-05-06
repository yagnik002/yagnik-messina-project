namespace Rishvi.Modules.Tasks.Models.DTO;

public class TaskDto
{
    public Guid Id { get; set; }
    public string TaskTitle { get; set; }
    public string TaskDescription { get; set; }
    public string TaskTypeName { get; set; }
    public string TaskPriorityName { get; set; }
    public string TaskStatusName { get; set; }
    public string Sequence { get; set; }
    public string CreatedBy { get; set; }

    public Guid? ParentTaskId { get; set; }
    public Guid CurrentTaskStatusId { get; set; }
    public Guid TaskPriorityId { get; set; }
    public Guid TaskTypeId { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

}
