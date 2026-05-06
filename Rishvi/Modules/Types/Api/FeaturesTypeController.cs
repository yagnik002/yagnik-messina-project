using Rishvi.Modules.Types.Data.Permissions;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Services;

namespace Rishvi.Modules.Types.Api;

/// <summary>
/// Controller for managing feature types.
/// </summary>
[Route("api/features-types")]
public class FeaturesTypeController : BaseController
{
    private readonly IFeaturesTypeService _featuresTypeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="FeaturesTypeController"/> class.
    /// </summary>
    /// <param name="featuresTypeService">The features type service.</param>
    public FeaturesTypeController(
        IFeaturesTypeService featuresTypeService)
    {
        _featuresTypeService = featuresTypeService;
    }

    /// <summary>
    /// Gets a list of feature types based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of feature types.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.List])]
    public async Task<IActionResult> Get([FromQuery] FeaturesTypeFilterDto dto)
    {
        return Result(await _featuresTypeService.ListAsync(dto, HttpContext.Request.Headers));
    }

    
    /// <summary>
    /// Gets a feature type by its ID.
    /// </summary>
    /// <param name="id">The ID of the feature type.</param>
    /// <returns>The feature type with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _featuresTypeService.ByIdAsync(id));
    }
    
    /// <summary>
    /// Creates a new feature type.
    /// </summary>
    /// <param name="dto">The feature type data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.Create])]
    public async Task<IActionResult> Post([FromBody] FeaturesTypeCreateDto dto)
    {
        return Result(await _featuresTypeService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing feature type.
    /// </summary>
    /// <param name="dto">The feature type data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] FeaturesTypeEditDto dto)
    {
        return Result(await _featuresTypeService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes feature types based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the feature types to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _featuresTypeService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edits and deletes a feature type.
    /// </summary>
    /// <param name="id">The ID of the feature type to edit.</param>
    /// <param name="deleteId">The ID of the feature type to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-features-type")]
    [AuthorizeApiAdminUser(permissions: [FeaturesTypePermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _featuresTypeService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets all active features by category and eBay category.
    /// </summary>
    /// <param name="dto">The data transfer object containing category and eBay category information.</param>
    /// <returns>A list of all active features by category and eBay category.</returns>
    [HttpPost, Route("get-all-active-features-by-category-and-ebay-category")]
    public async Task<IActionResult> GetAllActiveFeaturesByCategoryAndEbayCategory([FromBody] GetFeaturesTypeDto dto)
    {
        return Result(await _featuresTypeService.GetAllActiveFeaturesByCategoryAndEbayCategory(dto));
    }
}
