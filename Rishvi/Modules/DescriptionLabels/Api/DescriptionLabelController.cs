using Rishvi.Modules.DescriptionLabels.Data.Permissions;
using Rishvi.Modules.DescriptionLabels.Models.DTOs;
using Rishvi.Modules.DescriptionLabels.Services;

namespace Rishvi.Modules.DescriptionLabels.Api;

/// <summary>
/// Controller for managing description labels.
/// </summary>
[Route("api/description-label")]
public class DescriptionLabelController : BaseController
{
    private readonly IDescriptionLabelAdminService _descriptionLabelAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DescriptionLabelController"/> class.
    /// </summary>
    /// <param name="descriptionLabelAdminService">The description label admin service.</param>
    public DescriptionLabelController(
        IDescriptionLabelAdminService descriptionLabelAdminService)
    {
        _descriptionLabelAdminService = descriptionLabelAdminService;
    }

    /// <summary>
    /// Gets a list of description labels based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of description labels.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [DescriptionLabelPermission.List])]
    public async Task<IActionResult> Get([FromQuery] DescriptionLabelFilterDto dto)
    {
        return Result(await _descriptionLabelAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a description label by its ID.
    /// </summary>
    /// <param name="id">The ID of the description label.</param>
    /// <returns>The description label with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [DescriptionLabelPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _descriptionLabelAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Searches for description labels based on the provided search term.
    /// </summary>
    /// <param name="search">The search term.</param>
    /// <returns>A list of description labels that match the search term.</returns>
    [HttpGet("search/{search}")]
    public async Task<IActionResult> Get(string search)
    {
        return Result(await _descriptionLabelAdminService.SearchAsync(search));
    }

    /// <summary>
    /// Creates a new description label.
    /// </summary>
    /// <param name="dto">The description label data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [DescriptionLabelPermission.Create])]
    public async Task<IActionResult> Post([FromBody] DescriptionLabelCreateDto dto)
    {
        return Result(await _descriptionLabelAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing description label.
    /// </summary>
    /// <param name="dto">The description label data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [DescriptionLabelPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] DescriptionLabelEditDto dto)
    {
        return Result(await _descriptionLabelAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes description labels based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the description labels to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [DescriptionLabelPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _descriptionLabelAdminService.DeleteAsync(dto));
    }
}
