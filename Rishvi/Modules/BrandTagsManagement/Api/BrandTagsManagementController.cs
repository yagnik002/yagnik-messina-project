using Rishvi.Modules.BrandTagsManagement.Data.Permissions;
using Rishvi.Modules.BrandTagsManagement.Models.DTOs;
using Rishvi.Modules.BrandTagsManagement.Services;

namespace Rishvi.Modules.BrandTagsManagement.Api;

/// <summary>
/// Controller for managing brand tags.
/// </summary>
[Route("api/BrandTagsManagement")]
public class BrandTagsManagementController : BaseController
{
    private readonly IBrandTagsAdminService _brandTagsAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="BrandTagsManagementController"/> class.
    /// </summary>
    /// <param name="brandTagsAdminService">The brand tags admin service.</param>
    public BrandTagsManagementController(
        IBrandTagsAdminService brandTagsAdminService)
    {
        _brandTagsAdminService = brandTagsAdminService;
    }

    /// <summary>
    /// Gets a list of brand tags based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of brand tags.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [BrandTagsManagementPermission.List])]
    public async Task<IActionResult> Get([FromQuery] BrandTagsFilterDto dto)
    {
        return Result(await _brandTagsAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a brand tag by its ID.
    /// </summary>
    /// <param name="id">The ID of the brand tag.</param>
    /// <returns>The brand tag with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [BrandTagsManagementPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _brandTagsAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new brand tag.
    /// </summary>
    /// <param name="dto">The brand tag data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [BrandTagsManagementPermission.Create])]
    public async Task<IActionResult> Post([FromBody] BrandTagsCreateDto dto)
    {
        return Result(await _brandTagsAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing brand tag.
    /// </summary>
    /// <param name="dto">The brand tag data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [BrandTagsManagementPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] BrandTagsEditDto dto)
    {
        return Result(await _brandTagsAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes brand tags based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the brand tags to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [BrandTagsManagementPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _brandTagsAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Gets all brands.
    /// </summary>
    /// <returns>A list of all brands.</returns>
    [HttpGet("getBrands")]
    public async Task<IActionResult> GetBrands()
    {
        return Result(await _brandTagsAdminService.GetAllBrand());
    }

    /// <summary>
    /// Gets brand tags by brand ID.
    /// </summary>
    /// <param name="id">The ID of the brand.</param>
    /// <returns>A list of brand tags for the specified brand.</returns>
    [HttpGet("get-tags-by-brand-id/{id:Guid}")]
    public async Task<IActionResult> getBrandTagsById(Guid id)
    {
        var data = await _brandTagsAdminService.GetTagsByBrandId(id);
        var result = await new Result().SetDataAsync(data);
        return Result(result);
    }
}
