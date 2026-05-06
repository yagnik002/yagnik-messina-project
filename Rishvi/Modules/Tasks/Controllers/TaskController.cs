using Rishvi.Modules.Tasks.Data.Permission;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

using Task = Rishvi.Modules.Tasks.Models.Task;

namespace Rishvi.Modules.Tasks.Controllers;

/// <summary>
/// Controller for managing tasks.
/// </summary>
[Route("api/task")]
public class TaskController : BaseController
{
    private readonly ITaskService _taskService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskController"/> class.
    /// </summary>
    /// <param name="taskService">The task service.</param>
    public TaskController(
        ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Gets a list of tasks based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of tasks.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([TasksPermission.List])]
    public async Task<IActionResult> Get([FromQuery] TaskFilterDto dto)
    {
        return Result(await _taskService.GetTasksAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a task by its ID.
    /// </summary>
    /// <param name="id">The ID of the task.</param>
    /// <returns>The task with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [VersionPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _taskService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="dto">The task data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([TasksPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] Task dto)
    {
        return Result(await _taskService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes tasks based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the tasks to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([TasksPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _taskService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new task.
    /// </summary>
    /// <param name="dto">The task data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([TasksPermission.Create])]
    public async Task<IActionResult> Post([FromBody] Task dto)
    {
        return Result(await _taskService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    
}
