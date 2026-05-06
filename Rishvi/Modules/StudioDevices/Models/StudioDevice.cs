using Rishvi.Modules.Devices.Models;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.StudioDevices.Models;

public class StudioDevice : IModificationHistory
{
    public Guid Id { get; set; }
    
    public Guid StudioId { get; set; }
    public LookUp Studio { get; set; }
    
    public Guid DeviceId { get; set; }
    public Device Device { get; set; }
    
    public bool IsActive { get; set; }

    public Guid CreatedById { get; set; }
    public AdminUser CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
