using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.Models.Mappers;

/// <summary>
/// Represents a mapping profile for StudioDevices entities.
/// </summary>
public class StudioDevicesMappingProfile : Profile
{
    public StudioDevicesMappingProfile()
    {
        CreateMap<StudioDevicesCreateDto, StudioDevice>();

        CreateMap<StudioDevicesEditDto, StudioDevice>();

        CreateMap<StudioDevice, StudioDevicesGetByIdDto>()
            .ForMember(dest => dest.StudioName, opt => opt.MapFrom(src => src.Studio.BrandName))
            .ForMember(dest => dest.DeviceName, opt => opt.MapFrom(src => src.Device.DeviceId));
    }
}
