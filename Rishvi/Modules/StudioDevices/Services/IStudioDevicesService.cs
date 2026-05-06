using Rishvi.Modules.StudioDevices.Models.DTOs;

namespace Rishvi.Modules.StudioDevices.Services;

/// <summary>
/// Represents a service for studio device entities.
/// </summary>
public interface IStudioDevicesService
{
    Task<Result> ListAsync(
        StudioDevicesFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> ByDeviceIdAsync(
        string deviceId);

    Task<Result> GetAllStudioDevicesAsync();

    Task<Result> CreateAsync(
        StudioDevicesCreateDto dto,
        IHeaderDictionary header);

    Task<Result> EditAsync(
        StudioDevicesEditDto dto);

    Task<Result> DeleteAsync(
        IdsDto dto);

}
