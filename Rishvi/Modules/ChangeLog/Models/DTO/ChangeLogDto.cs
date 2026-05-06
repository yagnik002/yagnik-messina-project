namespace Rishvi.Modules.ChangeLog.Models.DTO;

public class ChangeLogDto
{
    public Guid Id { get; set; }
    public Guid VersionId { get; set; }
    public string VersionNumber { get; set; }

    public string ChangeLogDescription { get; set; }
    public string CreatedBy { get; set; }

    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid PublishedById { get; set; }
    public DateTime? PublishedAt { get; set; }

}
