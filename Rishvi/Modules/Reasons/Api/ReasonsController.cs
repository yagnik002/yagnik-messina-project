using Rishvi.Modules.Reasons.Data.Permissions;
using Rishvi.Modules.Reasons.Models.DTOs;
using Rishvi.Modules.Reasons.Services;

namespace Rishvi.Modules.Reasons.Api;

/// <summary>
/// Controller for managing reasons.
/// </summary>
[Route("api/Reasons")]
public class ReasonsController : BaseController
{
    private readonly IReasonsService _reasonsService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReasonsController"/> class.
    /// </summary>
    /// <param name="reasonsService">The reasons service.</param>
    public ReasonsController(
        IReasonsService reasonsService)
    {
        _reasonsService = reasonsService;
    }

    /// <summary>
    /// Gets a list of reasons based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of reasons.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [ReasonsPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] ReasonsFilterDto dto)
    {
        return Result(
            await _reasonsService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a reason by its ID.
    /// </summary>
    /// <param name="id">The ID of the reason.</param>
    /// <returns>The reason with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ReasonsPermission.Edit])]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Result(
            await _reasonsService
                .ByIdAsync(id));
    }

    /// <summary>
    /// Gets all reasons.
    /// </summary>
    /// <returns>A list of all reasons.</returns>
    [HttpGet("get-all-reasons")]
    public async Task<IActionResult> GetAllReasons()
    {
        return Result(
            await _reasonsService
                .GetAllReasonsAsync());
    }

    /// <summary>
    /// Creates a new reason.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [ReasonsPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] ReasonsCreateDto dto)
    {
        return Result(
            await _reasonsService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing reason.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [ReasonsPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] ReasonsEditDto dto)
    {
        return Result(
            await _reasonsService
                .EditAsync(dto));
    }

    /// <summary>
    /// Deletes reasons based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the reasons to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ReasonsPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await _reasonsService
                .DeleteAsync(dto));
    }
}
