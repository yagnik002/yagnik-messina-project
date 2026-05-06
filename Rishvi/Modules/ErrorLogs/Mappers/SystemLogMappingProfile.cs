using Rishvi.Modules.ErrorLogs.Models;
using Rishvi.Modules.ErrorLogs.Models.DTOs;

namespace Rishvi.Modules.ErrorLogs.Mappers;

/// <summary>
/// Represents a mapping profile for SystemLog entities.
/// </summary>
public class SystemLogMappingProfile : Profile
{
    public SystemLogMappingProfile()
    {
        CreateMap<SystemLog, SystemLogListDto>();
    }
}
