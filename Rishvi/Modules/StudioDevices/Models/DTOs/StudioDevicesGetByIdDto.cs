namespace Rishvi.Modules.StudioDevices.Models.DTOs;

public class StudioDevicesGetByIdDto
{
    public Guid Id { get; set; }
    
    public Guid StudioId { get; set; }
    public string StudioName { get; set; }

    public Guid DeviceId { get; set; }
    public string DeviceName { get; set; }
        
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; }
}
