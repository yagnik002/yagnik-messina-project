namespace Rishvi.Modules.Tasks.Models.DTO;

public class VersionDto
{
    public Guid? Id { get; set; }
    public string VersionNumber { get; set; }
    public bool IsActive { get; set; }
    public bool IsStaging { get; set; }
    public bool IsProduction { get; set; }
    public bool IsCurrentVersion { get; set; }
    public bool IsLatestVersion { get; set; }
    public bool IsDelete { get; set; }
    public Guid? CreatedById { get; set; }

    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
