using Rishvi.Modules.ImageProcessingSettings.Data.Permissions;
using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;
using Rishvi.Modules.ImageProcessingSettings.Services;

namespace Rishvi.Modules.ImageProcessingSettings.Api;

/// <summary>
/// Controller for managing image processing settings.
/// </summary>
[Route("api/image-processing-settings")]
public class ImageProcessingSettingsController(
    IImageProcessingSettingsService iImageProcessingSettingsService) 
    : BaseController
{
    /// <summary>
    /// Gets a list of image enactment settings based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of image enactment settings.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingSettingsPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] FilterImageProcessingSettingsRequest dto)
    {
        return Result(
            await iImageProcessingSettingsService
                .ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a image enactment setting by its ID.
    /// </summary>
    /// <param name="id">The ID of the image enactment setting.</param>
    /// <returns>The image enactment setting with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingSettingsPermission.Edit])]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Result(
            await iImageProcessingSettingsService
                .ByIdAsync(id));
    }
    
    /// <summary>
    /// Creates a new image enactment setting.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingSettingsPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] CreateImageProcessingSettingRequest dto)
    {
        return Result(
            await iImageProcessingSettingsService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing image enactment setting.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingSettingsPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] EditImageProcessingSettingRequest dto)
    {
        return Result(
            await iImageProcessingSettingsService
                .EditAsync(dto));
    }

    /// <summary>
    /// Deletes image enactment settings based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the image enactment settings to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingSettingsPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await iImageProcessingSettingsService
                .DeleteAsync(dto));
    }
}
