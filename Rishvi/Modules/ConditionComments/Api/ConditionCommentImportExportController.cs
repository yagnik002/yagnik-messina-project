using ExcelDataReader;

using Rishvi.Modules.ConditionComments.Models.DTOs;
using Rishvi.Modules.ConditionComments.Services;
using Rishvi.Modules.Core.Helpers;

namespace Rishvi.Modules.ConditionComments.Api;

/// <summary>
/// Controller for handling import and export of condition comments.
/// </summary>
[Route("api/condition-comment-import-export")]
public class ConditionCommentImportExportController : BaseController
{
    private readonly IConditionCommentAdminService _conditionCommentService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConditionCommentImportExportController"/> class.
    /// </summary>
    /// <param name="conditionCommentService">The condition comment service.</param>
    public ConditionCommentImportExportController(
        IConditionCommentAdminService conditionCommentService)
    {
        _conditionCommentService = conditionCommentService;
    }

    /// <summary>
    /// Imports condition comments from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-condition-comment")]
    public async Task<IActionResult> Add([FromForm] ConditionCommentImportDto upload)
    {
        try
        {
            if (upload == null || upload.ImportFile == null || upload.ImportFile.Length == 0)
                return Result(
                    await new Result()
                        .SetErrorAsync("Please upload .xlsx file."));

            string fileExtension = Path.GetExtension(upload.ImportFile.FileName);

            if (fileExtension == ".xlsx")
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                var readStream = upload.ImportFile.OpenReadStream();

                using (var reader = ExcelReaderFactory.CreateReader(readStream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (data) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });

                    var dataTable = result.Tables[0];

                    List<ConditionCommentImportCreateDto> conditionCommentList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                ConditionCommentImportCreateDto conditionComment = new();

                                conditionComment.ConditionCommentName = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                conditionComment.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                conditionCommentList.Add(conditionComment);
                            }
                            catch (Exception ex)
                            {
                                return Result(
                                    new Result()
                                        .SetError(ex.Message));

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return Result(
                            new Result()
                                .SetError(ex.Message));

                    }

                    if (conditionCommentList != null && conditionCommentList.Count > 0)
                    {
                        return Result(
                            await _conditionCommentService
                                .ImportConditionCommentAsync(conditionCommentList));
                    }
                    else
                    {
                        return Result(
                            new Result()
                                .SetError("Uploaded file have not data."));
                    }
                }
            }
            else
            {
                return Result(
                    new Result()
                        .SetError("Please upload .xlsx file."));
            }
        }
        catch (Exception ex)
        {
            return Result(
                new Result()
                    .SetError(ex.Message));
        }
    }
}
