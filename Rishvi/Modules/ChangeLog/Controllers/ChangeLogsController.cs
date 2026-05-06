using Rishvi.Modules.ChangeLog.Data.Permissions;
using Rishvi.Modules.ChangeLog.Models;
using Rishvi.Modules.ChangeLog.Models.DTO;
using Rishvi.Modules.ChangeLog.Services;

namespace Rishvi.Modules.ChangeLog.Controllers;

/// <summary>
/// Controller for managing change logs.
/// </summary>
[Route("api/change-logs")]
public class ChangeLogsController : BaseController
{
    private readonly IChangeLogService _changeLogService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogsController"/> class.
    /// </summary>
    /// <param name="changeLogService">The change log service.</param>
    public ChangeLogsController(
        IChangeLogService changeLogService)
    {
        _changeLogService = changeLogService;
    }

    /// <summary>
    /// Gets a list of change logs based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of change logs.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([ChangeLogPermission.List])]
    public async Task<IActionResult> Get(ChangeLogFilterDto dto)
    {
        return Result(await _changeLogService.GetChangeLogsAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a change log by its ID.
    /// </summary>
    /// <param name="id">The ID of the change log.</param>
    /// <returns>The change log with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ChangeLogPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _changeLogService.ByIdAsync(id));
    }
    
    /// <summary>
    /// Updates an existing change log.
    /// </summary>
    /// <param name="dto">The change log data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([ChangeLogPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ChangeLogs dto)
    {
        return Result(await _changeLogService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes change logs based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the change logs to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([ChangeLogPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _changeLogService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new change log.
    /// </summary>
    /// <param name="dto">The change log data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([ChangeLogPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ChangeLogs dto)
    {
        return Result(await _changeLogService.CreateAsync(dto, HttpContext.Request.Headers));
    }

  
}
