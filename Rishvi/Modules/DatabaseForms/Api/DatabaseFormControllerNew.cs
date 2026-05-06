using Rishvi.Modules.DatabaseForms.Data.Permissions;
using Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

namespace Rishvi.Modules.DatabaseForms.Api;

public partial class DatabaseFormsController
{
    /// <summary>
    /// Removes S3 Edited Images based on the request
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpDelete("remove-s3-edited-images")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Edit])]
    public async Task<IActionResult> RemoveS3EditedImages(
        [FromBody] RemoveS3EditedImagesRequest request)
    {
        var response = await _databaseFormService
            .RemoveS3EditedImagesAsync(request);
        
        return Result(response);
    }
}
