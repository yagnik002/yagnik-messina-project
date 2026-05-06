namespace Rishvi.Modules.ChangeLog.Models.DTO;

public class ChangeLogWiseTaskDto
{
    public Guid Id { get; set; }
    public Guid ChangeLogId { get; set; }
    public string ChangeLogWiseTaskDescription { get; set; }
    public string ChangeLogDescription { get; set; }
    public string CreatedBy { get; set; }
    public string TaskTitle { get; set; }

    public Guid TaskId { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
