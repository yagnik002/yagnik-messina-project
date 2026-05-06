using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for handling import and export operations related to expressions for applicable fields.
/// </summary>
[Route("api/expression-for-applicable-field-import-export")]
public class ExpressionForApplicableFieldImportExportController : BaseController
{
    private readonly IExpressionForApplicableFieldAdminService _expressionForApplicableFieldService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForApplicableFieldImportExportController"/> class.
    /// </summary>
    /// <param name="expressionForApplicableFieldService">Service for handling expression for applicable field operations.</param>
    public ExpressionForApplicableFieldImportExportController(
        IExpressionForApplicableFieldAdminService expressionForApplicableFieldService)
    {
        _expressionForApplicableFieldService = expressionForApplicableFieldService;
    }

    /// <summary>
    /// Imports expressions for applicable fields from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-expression-for-applicable-field")]
    public async Task<IActionResult> Add([FromForm] ExpressionForApplicableFieldImportDto upload)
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

                    List<ExpressionForApplicableFieldImportCreateDto> expressionForApplicableFieldList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                ExpressionForApplicableFieldImportCreateDto expressionForApplicableField = new();

                                expressionForApplicableField.Name = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                expressionForApplicableField.BaseTable = row.ItemArray.Length >= 1 ? row.ItemArray[1].ToString().Trim() : "";
                                expressionForApplicableField.IdColumnName = row.ItemArray.Length >= 1 ? row.ItemArray[2].ToString().Trim() : "";
                                expressionForApplicableField.NameColumnName = row.ItemArray.Length >= 1 ? row.ItemArray[3].ToString().Trim() : "";
                                expressionForApplicableField.LookupMasterId = row.ItemArray.Length >= 1 ? (row.ItemArray[4] != DBNull.Value && !string.IsNullOrEmpty(row.ItemArray[4].ToString()) ? Convert.ToInt32(row.ItemArray[4]) : null) : null;
                                expressionForApplicableField.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);
                                expressionForApplicableFieldList.Add(expressionForApplicableField);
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

                    if (expressionForApplicableFieldList.Count != 0)
                    {
                        return Result(
                            await _expressionForApplicableFieldService
                                .ImportExpressionForApplicableFieldAsync(expressionForApplicableFieldList));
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
