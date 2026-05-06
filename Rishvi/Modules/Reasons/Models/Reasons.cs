namespace Rishvi.Modules.Reasons.Models;

public class Reason : IModificationHistory
{
    public Guid Id { get; set; }

    public string ReasonName { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
