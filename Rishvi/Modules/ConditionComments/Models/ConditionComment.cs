namespace Rishvi.Modules.ConditionComments.Models;

public class ConditionComment : IModificationHistory
{
    public Guid Id { get; set; }

    public string ConditionCommentName { get; set; }
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
