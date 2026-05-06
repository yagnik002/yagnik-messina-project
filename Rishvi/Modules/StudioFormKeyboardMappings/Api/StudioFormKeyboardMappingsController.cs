using Rishvi.Modules.StudioFormKeyboardMappings.Data.Permissions;
using Rishvi.Modules.StudioFormKeyboardMappings.Services;

using Rishvi.Modules.StudioFormKeyboardMappings.Models.DTOs;

namespace Rishvi.Modules.StudioFormKeyboardMappings.Api;

/// <summary>
/// Controller for managing StudioFormKeyboardMapping.
/// </summary>
[Route("api/studio-form-keyboard-mappings")]
public class StudioFormKeyboardMappingsController : BaseController
{
    private readonly IStudioFormKeyboardMappingsService _studioFormKeyboardMappingsService;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormKeyboardMappingsController"/> class.
    /// </summary>
    /// <param name="studioFormKeyboardMappingsService">The StudioFormKeyboardMapping service.</param>
    public StudioFormKeyboardMappingsController(
        IStudioFormKeyboardMappingsService studioFormKeyboardMappingsService)
    {
        _studioFormKeyboardMappingsService = studioFormKeyboardMappingsService;
    }

    /// <summary>
    /// Gets a list of StudioFormKeyboardMapping based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of StudioFormKeyboardMapping.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [StudioFormKeyboardMappingPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] StudioFormKeyboardMappingFilterDto dto)
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a StudioFormKeyboardMapping by its ID.
    /// </summary>
    /// <param name="id">The ID of the StudioFormKeyboardMapping.</param>
    /// <returns>The StudioFormKeyboardMapping with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [StudioFormKeyboardMappingPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .ByIdAsync(id));
    }
    
    /// <summary>
    /// Get all studio form components
    /// </summary>
    /// <returns>The list of studio form components</returns>
    [HttpGet("get-all-studio-form-components")]
    public async Task<IActionResult> GetAllStudioFormComponent()
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .GetAllStudioFormComponentsAsync());
    }
    
    
    
    /// <summary>
    /// Gets all StudioFormKeyboardMapping.
    /// </summary>
    /// <returns>A list of all StudioFormKeyboardMapping.</returns>
    [HttpGet("get-all-studio-form-keyboard-mappings")]
    public async Task<IActionResult> GetAllStudioFormKeyboardMapping()
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .GetAllStudioFormKeyboardMappingsAsync());
    }
    
    /// <summary>
    /// Creates a new StudioFormKeyboardMapping.
    /// </summary>
    /// <param name="dto">The StudioFormKeyboardMapping data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [StudioFormKeyboardMappingPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] CreateStudioFormKeyboardMappingRequest dto)
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Updates an existing StudioFormKeyboardMapping.
    /// </summary>
    /// <param name="dto">The StudioFormKeyboardMapping data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [StudioFormKeyboardMappingPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] UpdateStudioFormKeyboardMappingRequest dto)
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .EditAsync(dto));
    }
    
    /// <summary>
    /// Deletes StudioFormKeyboardMapping based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the StudioFormKeyboardMapping to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [StudioFormKeyboardMappingPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await _studioFormKeyboardMappingsService
                .DeleteAsync(dto));
    }
}
