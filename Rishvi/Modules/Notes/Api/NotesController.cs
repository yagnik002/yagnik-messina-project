using Rishvi.Modules.Notes.Data.Permissions;
using Rishvi.Modules.Notes.Models.DTOs;
using Rishvi.Modules.Notes.Services;

namespace Rishvi.Modules.Notes.Api;

/// <summary>
/// Controller for managing notes.
/// </summary>
[Route("api/Notes")]
public class NotesController : BaseController
{
    private readonly INotesAdminService _notesAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotesController"/> class.
    /// </summary>
    /// <param name="notesAdminService">The notes admin service.</param>
    public NotesController(
        INotesAdminService notesAdminService)
    {
        _notesAdminService = notesAdminService;
    }

    /// <summary>
    /// Gets a list of notes based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of notes.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [NotesPermission.List])]
    public async Task<IActionResult> Get([FromQuery] NotesFilterDto dto)
    {
        return Result(await _notesAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a note by its ID.
    /// </summary>
    /// <param name="id">The ID of the note.</param>
    /// <returns>The note with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [NotesPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _notesAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Searches for notes based on the provided search term.
    /// </summary>
    /// <param name="search">The search term.</param>
    /// <returns>A list of notes that match the search term.</returns>
    [HttpGet("search/{search}")]
    public async Task<IActionResult> Get(string search)
    {
        return Result(await _notesAdminService.SearchAsync(search));
    }
    
    /// <summary>
    /// Creates a new note.
    /// </summary>
    /// <param name="dto">The note data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [NotesPermission.Create])]
    public async Task<IActionResult> Post([FromBody] NotesCreateDto dto)
    {
        return Result(await _notesAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing note.
    /// </summary>
    /// <param name="dto">The note data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [NotesPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] NotesEditDto dto)
    {
        return Result(await _notesAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes notes based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the notes to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [NotesPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _notesAdminService.DeleteAsync(dto));
    }
}
