namespace Rishvi.Modules.ChangeLog.Models;

public class ChangeLogWiseTask : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid ChangeLogId { get; set; }
    public string ChangeLogWiseTaskDescription { get; set; }
    public Guid TaskId { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ChangeLogs ChangeLog { get; set; }
    public Tasks.Models.Task Task { get; set; }
    public AdminUser CreatedBy { get; set; }
    public AdminUser UpdatedBy { get; set; }
}
