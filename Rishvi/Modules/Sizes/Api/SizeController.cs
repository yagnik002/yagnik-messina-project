using Rishvi.Modules.Sizes.Data.Permissions;
using Rishvi.Modules.Sizes.Models.DTOs;
using Rishvi.Modules.Sizes.Services;

namespace Rishvi.Modules.Sizes.Api;

/// <summary>
/// Controller for managing sizes.
/// </summary>
[Route("api/sizes")]
public class SizesAdminController : BaseController
{
    private readonly ISizeAdminService _sizeAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SizesAdminController"/> class.
    /// </summary>
    /// <param name="sizeAdminService">The size admin service.</param>
    public SizesAdminController(
        ISizeAdminService sizeAdminService)
    {
        _sizeAdminService = sizeAdminService;
    }

    /// <summary>
    /// Gets a list of sizes based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of sizes.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.List])]
    public async Task<IActionResult> Get([FromQuery] SizeFilterDto dto)
    {
        return Result(await _sizeAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Gets a size by its ID.
    /// </summary>
    /// <param name="id">The ID of the size.</param>
    /// <returns>The size with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _sizeAdminService.ByIdAsync(id));
    }
    
    /// <summary>
    /// Creates a new size.
    /// </summary>
    /// <param name="dto">The size data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Create])]
    public async Task<IActionResult> Post([FromBody] SizeCreateDto dto)
    {
        return Result(await _sizeAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing size.
    /// </summary>
    /// <param name="dto">The size data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] SizeEditDto dto)
    {
        return Result(await _sizeAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes sizes based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the sizes to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _sizeAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edits and deletes a size based on the provided IDs.
    /// </summary>
    /// <param name="id">The ID of the size to edit.</param>
    /// <param name="deleteId">The ID of the size to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-size")]
    [AuthorizeApiAdminUser(permissions: [SizePermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _sizeAdminService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets the gender data for sizes.
    /// </summary>
    /// <returns>The gender data for sizes.</returns>
    [HttpGet("get-gender")]
    public async Task<IActionResult> GetGender()
    {
        return Result(await _sizeAdminService.GetGenderAsync());
    }

    /// <summary>
    /// Gets all active sizes by category and gender.
    /// </summary>
    /// <param name="dto">The size data transfer object.</param>
    /// <returns>A list of all active sizes by category and gender.</returns>
    [HttpPost, Route("get-all-active-size-by-category-and-gender")]
    public async Task<IActionResult> GetAllActiveSizeByCategoryAndGender([FromBody] GetSizeDto dto)
    {
        var result = await _sizeAdminService.GetAllActiveSizeByCategoryAndGender(dto);
        return Result(result);
    }

    /// <summary>
    /// Gets all sizes.
    /// </summary>
    /// <returns>A list of all sizes.</returns>
    [HttpGet("get-all-sizes")]
    public async Task<IActionResult> GetAllSizes()
    {
        return Result(await _sizeAdminService.GetAllSizesAsync());
    }
}
