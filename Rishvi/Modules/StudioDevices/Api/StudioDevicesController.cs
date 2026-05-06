using Rishvi.Modules.StudioDevices.Data.Permissions;
using Rishvi.Modules.StudioDevices.Models.DTOs;
using Rishvi.Modules.StudioDevices.Services;

namespace Rishvi.Modules.StudioDevices.Api;

/// <summary>
/// Controller for managing studio devices.
/// </summary>
[Route("api/Studio-Devices")]
public class StudioDevicesController : BaseController
{
    private readonly IStudioDevicesService _studioDevicesService;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudioDevicesController"/> class.
    /// </summary>
    /// <param name="studioDevicesService">The studio devices service.</param>
    public StudioDevicesController(
        IStudioDevicesService studioDevicesService)
    {
        _studioDevicesService = studioDevicesService;
    }

    /// <summary>
    /// Gets a list of studio devices based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of studio devices.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [StudioDevicesPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] StudioDevicesFilterDto dto)
    {
        return Result(
            await _studioDevicesService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a studio device by its ID.
    /// </summary>
    /// <param name="id">The ID of the studio device.</param>
    /// <returns>The studio device with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [StudioDevicesPermission.Edit])]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Result(
            await _studioDevicesService
                .ByIdAsync(id));
    }
    
    /// <summary>
    /// Gets a studio device by its device ID.
    /// </summary>
    /// <param name="deviceId">The ID of the device.</param>
    /// <returns>The studio device with the specified device ID.</returns>
    [HttpGet("device/{deviceId}")]
    public async Task<IActionResult> GetByDeviceId(string deviceId)
    {
        return Result(
            await _studioDevicesService
                .ByDeviceIdAsync(deviceId));
    }

    /// <summary>
    /// Gets all studio devices.
    /// </summary>
    /// <returns>A list of all studio devices.</returns>
    [HttpGet("get-all-studio-devices")]
    public async Task<IActionResult> GetAllStudioDevices()
    {
        return Result(
            await _studioDevicesService
                .GetAllStudioDevicesAsync());
    }

    /// <summary>
    /// Creates a new studio device.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [StudioDevicesPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] StudioDevicesCreateDto dto)
    {
        return Result(
            await _studioDevicesService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing studio device.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [StudioDevicesPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] StudioDevicesEditDto dto)
    {
        return Result(
            await _studioDevicesService
                .EditAsync(dto));
    }

    /// <summary>
    /// Deletes studio devices based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the studio devices to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [StudioDevicesPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await _studioDevicesService
                .DeleteAsync(dto));
    }
}
