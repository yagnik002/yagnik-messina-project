using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.StudioForms.Models.DTOs;
using Rishvi.Modules.StudioForms.Services;

namespace Rishvi.Modules.StudioForms.Api;

/// <summary>
/// Controller for handling import and export operations for studio forms.
/// </summary>
[Route("api/studio-form-import-export")]
public class StudioFormImportExportController : BaseController
{
    private readonly IStudioFormService _studioFormService;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormImportExportController"/> class.
    /// </summary>
    /// <param name="studioFormService">The studio form service.</param>
    public StudioFormImportExportController(
        IStudioFormService studioFormService)
    {
        _studioFormService = studioFormService;
    }

    /// <summary>
    /// Imports studio forms from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The uploaded file containing studio form data.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-studio-form")]
    public async Task<IActionResult> Add([FromForm] StudioFormImportDto upload)
    {
        try
        {
            if (upload == null || upload.ImportFile == null || upload.ImportFile.Length == 0)
                return Result(
                    await new Result()
                        .SetErrorAsync("Please upload .xlsx file!!"));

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

                    List<StudioFormImportCreateDto> studioFormList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                StudioFormImportCreateDto studioForm = new();

                                studioForm.StudioName = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                studioForm.SKU = row.ItemArray.Length >= 2 ? row.ItemArray[1].ToString().Trim() : "";
                                studioForm.ConsignmentId = row.ItemArray.Length >= 3 ? row.ItemArray[2].ToString().Trim() : "";
                                studioForm.UPC = row.ItemArray.Length >= 4 ? row.ItemArray[3].ToString().Trim() : "";
                                studioForm.Quantity = row.ItemArray.Length >= 5 ? Convert.ToInt32(row.ItemArray[4].ToString().Trim()) : 1;
                                studioForm.Gender = row.ItemArray.Length >= 6 ? row.ItemArray[5].ToString().Trim() : "";
                                studioForm.CategoryName = row.ItemArray.Length >= 7 ? row.ItemArray[6].ToString().Trim() : "";
                                studioForm.ConditionName = row.ItemArray.Length >= 8 ? row.ItemArray[7].ToString().Trim() : "";
                                studioForm.ConditionComment = row.ItemArray.Length >= 9 ? row.ItemArray[8].ToString().Trim() : "";

                                studioForm.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                studioFormList.Add(studioForm);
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

                    if (studioFormList.Count != 0)
                    {
                        return Result(
                            await _studioFormService
                                .ImportStudioFormAsync(studioFormList));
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
