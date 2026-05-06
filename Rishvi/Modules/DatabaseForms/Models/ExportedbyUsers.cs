using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.DatabaseForms.Models;

public class ExportedbyUsers : IModificationHistory
{
    public Guid Id { get; set; }

    public Guid StudioId { get; set; }
    public LookUp Studio { get; set; }
    public DateTime? ExportTime { get; set; }
    public Guid? ExportedById { get; set; }
    public AdminUser ExportedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime StudioCreatedAt { get; set; }
}
