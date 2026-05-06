using Rishvi.Modules.DatabaseForms.Data.Permissions;
using Rishvi.Modules.DatabaseForms.Models.DTOs;
using Rishvi.Modules.DatabaseForms.Services;

namespace Rishvi.Modules.DatabaseForms.Api;

/// <summary>
/// Controller for managing database form not working images.
/// </summary>
[Route("api/database-forms-not-working-image")]
public class DatabaseFormNotWorkingImageController : BaseController
{
    private readonly IDatabaseFormService _databaseFormService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormNotWorkingImageController"/> class.
    /// </summary>
    /// <param name="databaseFormService">The database form service.</param>
    public DatabaseFormNotWorkingImageController(
        IDatabaseFormService databaseFormService)
    {
        _databaseFormService = databaseFormService;
    }

    /// <summary>
    /// Gets the not working images based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter DTO.</param>
    /// <returns>A list of not working images.</returns>
    [HttpGet, Route("get")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormNotWorkingImagePermission.List])]
    public async Task<IActionResult> GetNotWorkingImagesAsync([FromQuery] DatabaseFormNotWorkingImageFilterDto dto)
    {
        return Result(await _databaseFormService.GetNotWorkingImagesAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates a database form not working image.
    /// </summary>
    /// <param name="dto">The DTO containing the image data to update.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPost, Route("update")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormNotWorkingImagePermission.Edit])]
    public async Task<IActionResult> UpdateDatabaseFormNotWorkingImageAsync([FromBody] DatabaseFormNotWorkingImageDto dto)
    {
        return Result(await _databaseFormService.UpdateDatabaseFormNotWorkingImageAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Adds a new database form not working image.
    /// </summary>
    /// <param name="dto">The DTO containing the image data to add.</param>
    /// <returns>The result of the add operation.</returns>
    [HttpPost, Route("add")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormNotWorkingImagePermission.Create])]
    public async Task<IActionResult> AddDatabaseFormNotWorkingImageAsync([FromBody] DatabaseFormNotWorkingImageDto dto)
    {
        return Result(await _databaseFormService.AddDatabaseFormNotWorkingImageAsync(dto, HttpContext.Request.Headers));
    }
}
