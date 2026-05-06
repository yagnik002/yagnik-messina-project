using Rishvi.Modules.Tags.Data.Permissions;
using Rishvi.Modules.Tags.Models.DTOs;
using Rishvi.Modules.Tags.Services;

namespace Rishvi.Modules.Tags.Api;

/// <summary>
/// Controller for managing tags.
/// </summary>
[Route("api/Tags")]
public class TagsController : BaseController
{
    private readonly ITagsAdminService _tagsAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TagsController"/> class.
    /// </summary>
    /// <param name="tagsAdminService">The tags admin service.</param>
    public TagsController(
        ITagsAdminService tagsAdminService)
    {
        _tagsAdminService = tagsAdminService;
    }

    /// <summary>
    /// Gets a list of tags based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of tags.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [TagsPermission.List])]
    public async Task<IActionResult> Get([FromQuery] TagsFilterDto dto)
    {
        return Result(await _tagsAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a tag by its ID.
    /// </summary>
    /// <param name="id">The ID of the tag.</param>
    /// <returns>The tag with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [TagsPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _tagsAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Searches for tags based on the provided search term.
    /// </summary>
    /// <param name="search">The search term.</param>
    /// <returns>A list of tags that match the search term.</returns>
    [HttpGet("search/{search}")]
    public async Task<IActionResult> Get(string search)
    {
        return Result(await _tagsAdminService.SearchAsync(search));
    }

    /// <summary>
    /// Gets all tags as key-value pairs.
    /// </summary>
    /// <returns>A list of all tags as key-value pairs.</returns>
    [HttpGet("get-all-tags")]
    public async Task<IActionResult> GetTagsKeyValue()
    {
        return Result(await _tagsAdminService.GetTagsKeyValue(HttpContext.Request.Headers));
    }

    /// <summary>
    /// Creates a new tag.
    /// </summary>
    /// <param name="dto">The tag data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [TagsPermission.Create])]
    public async Task<IActionResult> Post([FromBody] TagsCreateDto dto)
    {
        return Result(await _tagsAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing tag.
    /// </summary>
    /// <param name="dto">The tag data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [TagsPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] TagsEditDto dto)
    {
        return Result(await _tagsAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes tags based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the tags to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [TagsPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _tagsAdminService.DeleteAsync(dto));
    }

    
}
