using Rishvi.Modules.Devices.Models.DTOs;

namespace Rishvi.Modules.Devices.Services;

/// <summary>
/// Represents a service for device entities.
/// </summary>
public interface IDevicesService
{
    Task<Result> ListAsync(
        DevicesFilterDto dto,
        IHeaderDictionary header);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> GetAllDevicesAsync();

    Task<Result> CreateAsync(
        DevicesCreateDto dto,
        IHeaderDictionary header);

    Task<Result> DeleteAsync(
        IdsDto dto);
}
