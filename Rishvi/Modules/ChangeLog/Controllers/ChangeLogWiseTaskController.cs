using Rishvi.Modules.ChangeLog.Data.Permissions;
using Rishvi.Modules.ChangeLog.Models.DTO;
using Rishvi.Modules.ChangeLog.Services;
using Rishvi.Modules.ChangeLog.Models;

namespace Rishvi.Modules.ChangeLog.Controllers;

/// <summary>
/// Controller for managing ChangeLogWiseTask operations.
/// </summary>
[Route("api/change-log-wise-task")]
public class ChangeLogWiseTaskController : BaseController
{
    private readonly IChangeLogWiseTaskService _changeLogWiseTaskService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeLogWiseTaskController"/> class.
    /// </summary>
    /// <param name="changeLogWiseTaskService">The change log wise task service.</param>
    public ChangeLogWiseTaskController(
        IChangeLogWiseTaskService changeLogWiseTaskService)
    {
        _changeLogWiseTaskService = changeLogWiseTaskService;
    }

    /// <summary>
    /// Gets a list of change log wise tasks based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of change log wise tasks.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([ChangeLogWiseTaskPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ChangeLogWiseTaskFilterDto dto)
    {
        return Result(await _changeLogWiseTaskService.GetChangeLogWiseTaskAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a change log wise task by its ID.
    /// </summary>
    /// <param name="id">The ID of the change log wise task.</param>
    /// <returns>The change log wise task with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ChangeLogWiseTaskPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _changeLogWiseTaskService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing change log wise task.
    /// </summary>
    /// <param name="dto">The change log wise task data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([ChangeLogWiseTaskPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ChangeLogWiseTask dto)
    {
        return Result(await _changeLogWiseTaskService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes change log wise tasks based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the change log wise tasks to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([ChangeLogWiseTaskPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _changeLogWiseTaskService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates new change log wise tasks.
    /// </summary>
    /// <param name="dto">The list of change log wise task data transfer objects.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([ChangeLogWiseTaskPermission.Create])]
    public async Task<IActionResult> Post([FromBody] List<ChangeLogWiseTask> dto)
    {
        return Result(await _changeLogWiseTaskService.CreateAsync(dto, HttpContext.Request.Headers));
    }

}
