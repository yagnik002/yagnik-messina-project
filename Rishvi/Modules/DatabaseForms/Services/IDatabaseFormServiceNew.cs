using Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

namespace Rishvi.Modules.DatabaseForms.Services;

public partial interface IDatabaseFormService
{
    /// <summary>
    /// Removes S3 Edited Images, and also updates the IsBackgroundRemoveImageProcessed flag to false in StudioForm table
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<Result> RemoveS3EditedImagesAsync(RemoveS3EditedImagesRequest request);
}
