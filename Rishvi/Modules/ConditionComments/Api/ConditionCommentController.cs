using Rishvi.Modules.ConditionComments.Data.Permissions;
using Rishvi.Modules.ConditionComments.Models.DTOs;
using Rishvi.Modules.ConditionComments.Services;

namespace Rishvi.Modules.ConditionComments.Api;

/// <summary>
/// Controller for managing condition comments.
/// </summary>
[Route("api/condition-comment")]
public class ConditionCommentController : BaseController
{
    private readonly IConditionCommentAdminService _conditionCommentAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConditionCommentController"/> class.
    /// </summary>
    /// <param name="conditionCommentAdminService">The condition comment admin service.</param>
    public ConditionCommentController(
        IConditionCommentAdminService conditionCommentAdminService)
    {
        _conditionCommentAdminService = conditionCommentAdminService;
    }

    /// <summary>
    /// Gets a list of condition comments based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of condition comments.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ConditionCommentPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ConditionCommentFilterDto dto)
    {
        return Result(await _conditionCommentAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a condition comment by its ID.
    /// </summary>
    /// <param name="id">The ID of the condition comment.</param>
    /// <returns>The condition comment with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ConditionCommentPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _conditionCommentAdminService.ByIdAsync(id));
    }
    
    /// <summary>
    /// Creates a new condition comment.
    /// </summary>
    /// <param name="dto">The condition comment data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ConditionCommentPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ConditionCommentCreateDto dto)
    {
        return Result(await _conditionCommentAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing condition comment.
    /// </summary>
    /// <param name="dto">The condition comment data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [ConditionCommentPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ConditionCommentEditDto dto)
    {
        return Result(await _conditionCommentAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes condition comments based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the condition comments to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ConditionCommentPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _conditionCommentAdminService.DeleteAsync(dto));
    }


    /// <summary>
    /// Searches for condition comments based on the provided search term.
    /// </summary>
    /// <param name="search">The search term.</param>
    /// <returns>A list of condition comments that match the search term.</returns>
    [HttpGet("search/{search}")]
    public async Task<IActionResult> Get(string search)
    {
        return Result(await _conditionCommentAdminService.SearchAsync(search));
    }
}
