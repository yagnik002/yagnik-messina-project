using Rishvi.Modules.Devices.Models.DTOs;

namespace Rishvi.Modules.Devices.Models.Mappers;

/// <summary>
/// Represents a mapping profile for Reasons entities.
/// </summary>
public class DevicesMappingProfile : Profile
{
    public DevicesMappingProfile()
    {
        CreateMap<DevicesCreateDto, Device>();
        CreateMap<Device, DevicesGetByIdDto>();
    }
}
