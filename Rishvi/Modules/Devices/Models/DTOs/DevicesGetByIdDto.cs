namespace Rishvi.Modules.Devices.Models.DTOs;

public class DevicesGetByIdDto
{
    public Guid Id { get; set; }
    public string DeviceId { get; set; }
        
    public Guid CreatedById { get; set; }
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; }
}
