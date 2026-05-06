using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.StudioForms.Models;

public class StudioFormAssignedUser : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid StudioId { get; set; }

    public LookUp Studio { get; set; }

    public Guid AssignedUserId { get; set; }

    public AdminUser AssignedUser { get; set; }

    public DateTime StudioCreateDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid CreatedById { get; set; }

    public AdminUser CreatedBy { get; set; }
}
