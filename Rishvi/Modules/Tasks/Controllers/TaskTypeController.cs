using Rishvi.Modules.Tasks.Data.Permission;
using Rishvi.Modules.Tasks.Models;
using Rishvi.Modules.Tasks.Models.DTO;
using Rishvi.Modules.Tasks.Services;

namespace Rishvi.Modules.Tasks.Controllers;

/// <summary>
/// Controller for managing task types.
/// </summary>
[Route("api/task-type")]
public class TaskTypeController : BaseController
{
    private readonly ITaskTypeService _taskTypeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TaskTypeController"/> class.
    /// </summary>
    /// <param name="taskTypeService">The task type service.</param>
    public TaskTypeController(
        ITaskTypeService taskTypeService)
    {
        _taskTypeService = taskTypeService;
    }

    /// <summary>
    /// Gets a list of task types based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of task types.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser([TaskTypePermission.List])]
    public async Task<IActionResult> Get([FromQuery] TaskTypeFilterDto dto)
    {
        return Result(await _taskTypeService.GetTaskTypeAsync(dto, HttpContext.Request.Headers));
    }

    
    /// <summary>
    /// Gets a task type by its ID.
    /// </summary>
    /// <param name="id">The ID of the task type.</param>
    /// <returns>The task type with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [VersionPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _taskTypeService.ByIdAsync(id));
    }
    
    /// <summary>
    /// Updates an existing task type.
    /// </summary>
    /// <param name="dto">The task type data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPost, Route("edit")]
    [AuthorizeApiAdminUser([TaskTypePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TaskType dto)
    {
        return Result(await _taskTypeService.EditAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes task types based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the task types to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser([TaskTypePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _taskTypeService.DeleteAsync(dto.Ids));
    }

    /// <summary>
    /// Creates a new task type.
    /// </summary>
    /// <param name="dto">The task type data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser([TaskTypePermission.Create])]
    public async Task<IActionResult> Post([FromBody] TaskType dto)
    {
        return Result(await _taskTypeService.CreateAsync(dto, HttpContext.Request.Headers));
    }

}
