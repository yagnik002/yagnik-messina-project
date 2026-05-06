using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for handling import and export of expressions.
/// </summary>

[Route("api/expression-for-import-export")]
public class ExpressionForImportExportController : BaseController
{
    private readonly IExpressionForAdminService _expressionForService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForImportExportController"/> class.
    /// </summary>
    /// <param name="expressionForService">The service for handling expression operations.</param>
    public ExpressionForImportExportController(
        IExpressionForAdminService expressionForService)
    {
        _expressionForService = expressionForService;
    }

    /// <summary>
    /// Imports expressions from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
    [HttpPost, Route("import-expression-for")]
    public async Task<IActionResult> Add([FromForm] ExpressionForImportDto upload)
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

                    List<ExpressionForImportCreateDto> expressionForList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                ExpressionForImportCreateDto expressionFor = new();

                                expressionFor.Name = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                expressionFor.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                expressionForList.Add(expressionFor);
                            }
                            catch (Exception ex)
                            {
                                return Result(
                                     new Result()
                                        .SetErrorAsync(ex.Message));
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        return Result(
                             new Result()
                                .SetErrorAsync(ex.Message));
                    }

                    if (expressionForList.Count != 0)
                    {
                        return Result(
                            await _expressionForService
                                .ImportExpressionForAsync(expressionForList));
                    }
                    else
                    {
                        return Result(
                            new Result()
                                .SetErrorAsync("Uploaded file have not data."));
                    }
                }
            }
            else
            {
                return Result(
                    new Result()
                        .SetErrorAsync("Please upload .xlsx file."));
            }
        }
        catch (Exception ex)
        {
            return Result(
                new Result()
                    .SetErrorAsync(ex.Message));
        }
    }
}
