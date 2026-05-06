using Rishvi.Modules.Tasks.Data.Permission;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

namespace Rishvi.Modules.Tasks.Controllers;

/// <summary>
/// Controller for managing task priorities.
/// </summary>
[Route("api/task-priority")]
public class TaskPriorityController : BaseController
{
    private readonly ITaskPriorityService _taskPriorityService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskPriorityController"/> class.
    /// </summary>
    /// <param name="taskPriorityService">The task priority service.</param>
    public TaskPriorityController(
        ITaskPriorityService taskPriorityService)
    {
        _taskPriorityService = taskPriorityService;
    }

    /// <summary>
    /// Gets a list of task priorities based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of task priorities.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([TaskPriorityPermission.List])]
    public async Task<IActionResult> Get([FromQuery] TaskPriorityFilterDto dto)
    {
        return Result(await _taskPriorityService.GetTaskPriorityAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a task priority by its ID.
    /// </summary>
    /// <param name="id">The ID of the task priority.</param>
    /// <returns>The task priority with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [TaskPriorityPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _taskPriorityService.ByIdAsync(id));
    }

    /// <summary>
    /// Updates an existing task priority.
    /// </summary>
    /// <param name="dto">The task priority data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser([TaskPriorityPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TaskPriority dto)
    {
        return Result(await _taskPriorityService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes task priorities based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the task priorities to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([TaskPriorityPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _taskPriorityService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new task priority.
    /// </summary>
    /// <param name="dto">The task priority data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([TaskPriorityPermission.Create])]
    public async Task<IActionResult> Post([FromBody] TaskPriority dto)
    {
        return Result(await _taskPriorityService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    
}
