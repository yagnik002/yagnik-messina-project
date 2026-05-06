using Rishvi.Modules.ImageProcessingModels.Data.Permissions;
using Rishvi.Modules.ImageProcessingModels.Models.DTOs;
using Rishvi.Modules.ImageProcessingModels.Services;

namespace Rishvi.Modules.ImageProcessingModels.Api;

/// <summary>
/// Controller for managing image processing models.
/// </summary>
[Route("api/image-processing-models")]
public class ImageProcessingModelsController(
    IImageProcessingModelsService iImageProcessingModelsService) 
    : BaseController
{
    /// <summary>
    /// Gets a list of image processing models based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of image processing models.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingModelsPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] FilterImageProcessingModelsRequest dto)
    {
        return Result(
            await iImageProcessingModelsService
                .ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a image processing model by its ID.
    /// </summary>
    /// <param name="id">The ID of the image processing model.</param>
    /// <returns>The image processing model with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingModelsPermission.Edit])]
    public async Task<IActionResult> GetById(Guid id)
    {
        return Result(
            await iImageProcessingModelsService
                .ByIdAsync(id));
    }
    
    /// <summary>
    /// Gets all image processing models.
    /// </summary>
    /// <returns>A list of all image processing models.</returns>
    [HttpGet("get-all-image-processing-models")]
    public async Task<IActionResult> GetAllImageProcessingModels()
    {
        return Result(
            await iImageProcessingModelsService
                .GetAllImageProcessingModelsAsync());
    }
    
    /// <summary>
    /// Creates a new image processing model.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingModelsPermission.Create])]
    public async Task<IActionResult> Post(
        [FromBody] CreateImageProcessingModelRequest dto)
    {
        return Result(
            await iImageProcessingModelsService
                .CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing image processing model.
    /// </summary>
    /// <param name="dto">The reason data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingModelsPermission.Edit])]
    public async Task<IActionResult> Put(
        [FromBody] EditImageProcessingModelRequest dto)
    {
        return Result(
            await iImageProcessingModelsService
                .EditAsync(dto));
    }

    /// <summary>
    /// Deletes image processing models based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the image processing models to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ImageProcessingModelsPermission.Delete])]
    public async Task<IActionResult> Delete(
        [FromBody] IdsDto dto)
    {
        return Result(
            await iImageProcessingModelsService
                .DeleteAsync(dto));
    }
}
