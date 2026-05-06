namespace Rishvi.Modules.DatabaseForms.Models;

public class DatabaseFormDoNotUseImages : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid DatabaseFormId { get; set; }
    public DatabaseForm DatabaseForm { get; set; }

    public string ImageLink { get; set; }
    public string FolderName { get; set; }
    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
