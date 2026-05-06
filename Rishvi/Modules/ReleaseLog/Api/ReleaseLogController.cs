using Rishvi.Modules.ReleaseLog.Services;

namespace Rishvi.Modules.ReleaseLog.Api;

/// <summary>
/// Controller for managing release logs.
/// </summary>
[Route("api/release-note")]
public class ReleaseLogController : BaseController
{
    private readonly IReleaseLogService _releaseLogService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseLogController"/> class.
    /// </summary>
    /// <param name="releaseLogService">The release log service.</param>
    public ReleaseLogController(
       IReleaseLogService releaseLogService)
    {
        _releaseLogService = releaseLogService;
    }

    /// <summary>
    /// Gets tasks based on the version ID.
    /// </summary>
    /// <param name="id">The version ID.</param>
    /// <returns>A list of tasks associated with the specified version ID.</returns>
    [HttpGet, Route("tasks/{id:Guid}")]
    public async Task<IActionResult> GetTasksBasedOnVersionId(Guid id)
    {
        return Result(await _releaseLogService.GetTasksBasedOnVersionId(id));
    }

    /// <summary>
    /// Gets task types based on the version ID.
    /// </summary>
    /// <param name="id">The version ID.</param>
    /// <returns>A list of task types associated with the specified version ID.</returns>
    [HttpGet, Route("task-types/{id:Guid}")]
    public async Task<IActionResult> GetTaskTypesBasedOnVersionId(Guid id)
    {
        return Result(await _releaseLogService.GetTaskTypesBasedOnVersionId(id));
    }
}
