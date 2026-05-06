namespace Rishvi.Modules.Tags.Models;

public class Tags : IModificationHistory
{
    public Guid Id { get; set; }

    public string TagsName { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
