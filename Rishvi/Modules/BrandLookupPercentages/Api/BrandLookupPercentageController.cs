using Rishvi.Modules.BrandLookupPercentages.Data.Permissions;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.Modules.BrandLookupPercentages.Api;

/// <summary>
/// Controller for managing brand lookup percentages.
/// </summary>
[Route("api/brand-lookup-percentages")]
public class BrandLookupPercentagesController : BaseController
{
    private readonly IBrandLookupPercentageService _brandLookupPercentageService;

    /// <summary>
    /// Initializes a new instance of the <see cref="BrandLookupPercentagesController"/> class.
    /// </summary>
    /// <param name="brandLookupPercentageService">The brand lookup percentage service.</param>
    public BrandLookupPercentagesController(
        IBrandLookupPercentageService brandLookupPercentageService)
    {
        _brandLookupPercentageService = brandLookupPercentageService;
    }

    /// <summary>
    /// Gets a list of brand lookup percentages based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of brand lookup percentages.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [BrandLookupPercentagePermission.List])]
    public async Task<IActionResult> Get([FromQuery] BrandLookupPercentageFilterDto dto)
    {
        return Result(await _brandLookupPercentageService.ListAsync(dto));
    }
    
    /// <summary>
    /// Gets a brand lookup percentage by its ID.
    /// </summary>
    /// <param name="id">The ID of the brand lookup percentage.</param>
    /// <returns>The brand lookup percentage with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [BrandLookupPercentagePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _brandLookupPercentageService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new brand lookup percentage.
    /// </summary>
    /// <param name="dto">The brand lookup percentage data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [BrandLookupPercentagePermission.Create])]
    public async Task<IActionResult> Post([FromBody] BrandLookupPercentageCreateDto dto)
    {
        return Result(await _brandLookupPercentageService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing brand lookup percentage.
    /// </summary>
    /// <param name="dto">The brand lookup percentage data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [BrandLookupPercentagePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] BrandLookupPercentageEditDto dto)
    {
        return Result(await _brandLookupPercentageService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes brand lookup percentages based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the brand lookup percentages to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [BrandLookupPercentagePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _brandLookupPercentageService.DeleteAsync(dto));
    }
}
