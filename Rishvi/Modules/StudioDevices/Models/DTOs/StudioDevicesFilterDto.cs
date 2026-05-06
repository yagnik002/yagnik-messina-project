namespace Rishvi.Modules.StudioDevices.Models.DTOs;

public class StudioDevicesFilterDto : BaseFilterDto
{
    public StudioDevicesFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }
    
    public Guid? StudioId { get; set; }
    public Guid? DeviceId { get; set; }
    public Guid? CreatedById { get; set; }
}
