using Rishvi.Modules.ReleaseNotes.Data.Permissions;
using Rishvi.Modules.ReleaseNotes.Models.DTOs;
using Rishvi.Modules.ReleaseNotes.Services;

namespace Rishvi.Modules.ReleaseNotes.Api;

/// <summary>
/// Controller for managing release notes.
/// </summary>
[Route("api/release-notes")]
public class ReleaseNotesController : BaseController
{
    private readonly IReleaseNotesService _releaseNotesService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseNotesController"/> class.
    /// </summary>
    /// <param name="releaseNotesService">The release notes service.</param>
    public ReleaseNotesController(
        IReleaseNotesService releaseNotesService)
    {
        _releaseNotesService = releaseNotesService;
    }

    /// <summary>
    /// Gets a list of release notes based on the specified filter.
    /// </summary>
    /// <param name="dto">The release note filter DTO.</param>
    /// <returns>A list of release notes.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [ReleaseNotesPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] ReleaseNoteFilterDto dto)
    {
        return Result(
            await _releaseNotesService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a release note by its ID.
    /// </summary>
    /// <param name="id">The release note ID.</param>
    /// <returns>The release note.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ReleaseNotesPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(
            await _releaseNotesService
                .ByIdAsync(id));
    }

    /// <summary>
    /// Gets all release notes.
    /// </summary>
    /// <returns>A list of all release notes.</returns>
    [HttpGet("get-all-release-notes")]
    public async Task<IActionResult> GetAllReleaseNotes()
    {
        return Result(
            await _releaseNotesService
                .GetAllReleaseNotesAsync());
    }

    /// <summary>
    /// Creates a new release note.
    /// </summary>
    /// <param name="dto">The release note create DTO.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [ReleaseNotesPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] ReleaseNoteCreateDto dto)
    {
        return Result(
            await _releaseNotesService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Edits an existing release note.
    /// </summary>
    /// <param name="dto">The release note edit DTO.</param>
    /// <returns>The result of the edit operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [ReleaseNotesPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] ReleaseNoteEditDto dto)
    {
        return Result(
            await _releaseNotesService
                .EditAsync(dto));
    }

    /// <summary>
    /// Deletes release notes by their IDs.
    /// </summary>
    /// <param name="dto">The IDs DTO.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ReleaseNotesPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await _releaseNotesService
                .DeleteAsync(dto));
    }
}
