using Rishvi.Modules.CategoryOptions.Data.Permissions;
using Rishvi.Modules.CategoryOptions.Models.DTOs;
using Rishvi.Modules.CategoryOptions.Services;
using Rishvi.Modules.Sizes.Data.Permissions;

namespace Rishvi.Modules.CategoryOptions.Api;

/// <summary>
/// Controller for managing category options.
/// </summary>
[Route("api/category-options")]
public class CategoryOptionsAdminController : BaseController
{
    private readonly ICategoryOptionAdminService _categoryOptionAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryOptionsAdminController"/> class.
    /// </summary>
    /// <param name="categoryOptionAdminService">The category option admin service.</param>
    public CategoryOptionsAdminController(
        ICategoryOptionAdminService categoryOptionAdminService)
    {
        _categoryOptionAdminService = categoryOptionAdminService;
    }

    /// <summary>
    /// Gets a list of category options based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of category options.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [CategoryOptionPermission.List])]
    public async Task<IActionResult> Get([FromQuery] CategoryOptionFilterDto dto)
    {
        return Result(await _categoryOptionAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a category option by its ID.
    /// </summary>
    /// <param name="id">The ID of the category option.</param>
    /// <returns>The category option with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [CategoryOptionPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _categoryOptionAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new category option.
    /// </summary>
    /// <param name="dto">The category option data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [CategoryOptionPermission.Create])]
    public async Task<IActionResult> Post([FromBody] CategoryOptionCreateDto dto)
    {
        return Result(await _categoryOptionAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing category option.
    /// </summary>
    /// <param name="dto">The category option data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [CategoryOptionPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] CategoryOptionEditDto dto)
    {
        return Result(await _categoryOptionAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Edits and deletes a measurement for a category option.
    /// </summary>
    /// <param name="id">The ID of the category option.</param>
    /// <param name="deleteId">The ID of the measurement to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-measurement")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _categoryOptionAdminService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Deletes category options based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the category options to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [CategoryOptionPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _categoryOptionAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets category options for a specific category.
    /// </summary>
    /// <param name="id">The ID of the category.</param>
    /// <returns>The category options for the specified category.</returns>
    [HttpGet, Route("get-category-wise-category-options/{id:Guid}")]
    public async Task<IActionResult> GetCategoryWiseCategoryOptions(Guid? id)
    {
        return Result(await _categoryOptionAdminService.GetCategoryWiseCategoryOptions(id));
    }
}
