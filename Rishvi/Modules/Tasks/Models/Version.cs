namespace Rishvi.Modules.Tasks.Models;

public class Version : IModificationHistory
{
    public Guid Id { get; set; }
    public string VersionNumber { get; set; }
    public bool IsActive { get; set; }
    public bool IsStaging { get; set; }
    public bool IsProduction { get; set; }
    public bool IsCurrentVersion { get; set; }
    public bool IsLatestVersion { get; set; }
    public bool IsDelete { get; set; }
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid UpdatedById { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public AdminUser CreatedBy { get; set; }
    public AdminUser UpdatedBy { get; set; }
}
