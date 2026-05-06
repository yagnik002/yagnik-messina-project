namespace Rishvi.Modules.Tiktok.Models;

public class TiktokCategory : IModificationHistory
{
    public Guid Id { get; set; }

    public string CategoryName { get; set; }
    public string CategoryCode { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
