namespace Rishvi.Modules.Devices.Models.DTOs;

public class DevicesFilterDto : BaseFilterDto
{
    public DevicesFilterDto()
    {
        SortColumn = "CreatedAt";
        SortType = "DESC";
    }

    public string DeviceId { get; set; }
    public Guid? CreatedById { get; set; }
}
