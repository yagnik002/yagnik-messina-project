using Rishvi.Modules.Tasks.Data.Permission;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

using TaskStatus = Rishvi.Modules.Tasks.Models.TaskStatus;

namespace Rishvi.Modules.Tasks.Controllers;

/// <summary>
/// Controller for managing task statuses.
/// </summary>
[Route("api/task-status")]
public class TaskStatusController : BaseController
{
    private readonly ITaskStatusService _taskStatusService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskStatusController"/> class.
    /// </summary>
    /// <param name="taskStatusService">The task status service.</param>
    public TaskStatusController(
        ITaskStatusService taskStatusService)
    {
        _taskStatusService = taskStatusService;
    }

    /// <summary>
    /// Gets a list of task statuses based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of task statuses.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([TaskStatusPermission.List])]
    public async Task<IActionResult> Get([FromQuery] TaskStatusFilterDto dto)
    {
        return Result(await _taskStatusService.GetTaskStatusAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a task status by its ID.
    /// </summary>
    /// <param name="id">The ID of the task status.</param>
    /// <returns>The task status with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [TaskStatusPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _taskStatusService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing task status.
    /// </summary>
    /// <param name="dto">The task status data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([TaskStatusPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TaskStatus dto)
    {
        return Result(await _taskStatusService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes task statuses based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the task statuses to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([TaskStatusPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _taskStatusService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new task status.
    /// </summary>
    /// <param name="dto">The task status data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([TaskStatusPermission.Create])]
    public async Task<IActionResult> Post([FromBody] TaskStatus dto)
    {
        return Result(await _taskStatusService.CreateAsync(dto, HttpContext.Request.Headers));
    }

}
