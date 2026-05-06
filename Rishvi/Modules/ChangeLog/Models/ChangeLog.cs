namespace Rishvi.Modules.ChangeLog.Models;

public class ChangeLogs : IModificationHistory
{
    public Guid Id { get; set; }
    public Guid VersionId { get; set; }
    public string ChangeLogDescription { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid PublishedById { get; set; }
    public DateTime? PublishedAt { get; set; }
    public Tasks.Models.Version Version { get; set; }
    public AdminUser CreatedBy { get; set; }
    public AdminUser UpdatedBy { get; set; }
    public AdminUser PublishedBy { get; set; }
}
