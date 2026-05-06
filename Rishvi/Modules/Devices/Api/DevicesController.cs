using Rishvi.Modules.Devices.Data.Permissions;
using Rishvi.Modules.Devices.Models.DTOs;
using Rishvi.Modules.Devices.Services;

namespace Rishvi.Modules.Devices.Api;

/// <summary>
/// Controller for managing devices.
/// </summary>
[Route("api/Devices")]
public class DevicesController : BaseController
{
    private readonly IDevicesService _devicesService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevicesController"/> class.
    /// </summary>
    /// <param name="devicesService">The devices service.</param>
    public DevicesController(
        IDevicesService devicesService)
    {
        _devicesService = devicesService;
    }

    /// <summary>
    /// Gets a list of devices based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of devices.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [DevicesPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] DevicesFilterDto dto)
    {
        return Result(
            await _devicesService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a device by its ID.
    /// </summary>
    /// <param name="id">The ID of the device.</param>
    /// <returns>The device with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DevicesPermission.Edit])]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Result(
            await _devicesService
                .ByIdAsync(id));
    }

    /// <summary>
    /// Gets all devices.
    /// </summary>
    /// <returns>A list of all devices.</returns>
    [HttpGet("get-all-devices")]
    public async Task<IActionResult> GetAllDevices()
    {
        return Result(
            await _devicesService
                .GetAllDevicesAsync());
    }

    /// <summary>
    /// Creates a new device.
    /// </summary>
    /// <param name="dto">The device data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [DevicesPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] DevicesCreateDto dto)
    {
        return Result(
            await _devicesService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes device based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the devices to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [DevicesPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await _devicesService
                .DeleteAsync(dto));
    }
}
