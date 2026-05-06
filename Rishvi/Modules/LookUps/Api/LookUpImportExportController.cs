using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.LookUps.Models.DTOs;
using Rishvi.Modules.LookUps.Services;

namespace Rishvi.Modules.LookUps.Api;

/// <summary>
/// Controller for handling LookUp import and export operations.
/// </summary>
[Route("api/look-up-import-export")]
public class LookUpImportExportController : BaseController
{
    private readonly ILookUpService _lookUpService;

    /// <summary>
    /// Initializes a new instance of the <see cref="LookUpImportExportController"/> class.
    /// </summary>
    /// <param name="lookUpService">The LookUp service.</param>
    public LookUpImportExportController(
        ILookUpService lookUpService)
    {
        _lookUpService = lookUpService;
    }

    /// <summary>
    /// Imports LookUp data from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The LookUp import data transfer object containing the file and LookUpMasterId.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-look-up")]
    public async Task<IActionResult> Add([FromForm] LookUpImportDto upload)
    {
        try
        {
            if (upload == null || upload.LookUpMasterId == 0 || upload.ImportFile == null || upload.ImportFile.Length == 0)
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

                    List<LookUpCreateDto> lookUpList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            LookUpCreateDto lookUp = new();

                            lookUp.BrandName = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                            lookUp.LookUpMasterId = upload.LookUpMasterId;
                            lookUp.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);
                            lookUpList.Add(lookUp);
                        }
                    }
                    catch (Exception ex)
                    {
                        return Result(
                             new Result()
                                .SetErrorAsync(ex.Message));
                    }

                    if (lookUpList.Count != 0)
                    {
                        return Result(
                            await _lookUpService
                                .ImportLookUpsAsync(lookUpList));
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
