using Rishvi.Modules.ErrorLogs.Data.Permissions;
using Rishvi.Modules.ErrorLogs.Models.DTOs;
using Rishvi.Modules.ErrorLogs.Services;

namespace Rishvi.Modules.ErrorLogs.Api;

/// <summary>
/// Controller for managing system logs.
/// </summary>
[ApiExplorerSettings(IgnoreApi = true)]
[ApiController]
[Route("api/admin/systemlog/v1")]
public class SystemLogApiController : BaseApiController
{
    private readonly ISystemLogService _systemLogService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SystemLogApiController"/> class.
    /// </summary>
    /// <param name="systemLogService">The system log service.</param>
    public SystemLogApiController(ISystemLogService systemLogService)
    {
        _systemLogService = systemLogService;
    }

    /// <summary>
    /// Gets a list of system logs based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of system logs.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([SystemLogPermission.List])]
    public async Task<IActionResult> Get([FromQuery] SystemLogFilterDto dto)
    {
        return Result(await _systemLogService.ListAsync(dto));
    }

    /// <summary>
    /// Gets a system log by its ID.
    /// </summary>
    /// <param name="id">The ID of the system log.</param>
    /// <returns>The system log with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser([SystemLogPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _systemLogService.ByIdAsync(id));
    }

    /// <summary>
    /// Deletes system logs based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the system logs to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([SystemLogPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _systemLogService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets the status of the system logs.
    /// </summary>
    /// <returns>The status of the system logs.</returns>
    [HttpGet, Route("status")]
    [AuthorizeApiAdminUser([SystemLogPermission.List])]
    public async Task<IActionResult> GetStatus()
    {
        return Result(await _systemLogService.GetStatus());
    }
}
