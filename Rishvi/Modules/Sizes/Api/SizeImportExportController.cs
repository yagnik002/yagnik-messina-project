using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Sizes.Models.DTOs;
using Rishvi.Modules.Sizes.Services;

namespace Rishvi.Modules.Sizes.Api;

/// <summary>
/// Controller for handling size import and export operations.
/// </summary>
[Route("api/size-import-export")]
public class SizeImportExportController : BaseController
{
    private readonly ISizeAdminService _sizeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SizeImportExportController"/> class.
    /// </summary>
    /// <param name="sizeService">The size service.</param>
    public SizeImportExportController(
        ISizeAdminService sizeService)
    {
        _sizeService = sizeService;
    }

    /// <summary>
    /// Imports size data from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The size import DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-size")]
    public async Task<IActionResult> Add([FromForm] SizeImportDto upload)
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

                    List<SizeImportCreateDto> sizeList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                SizeImportCreateDto size = new();

                                size.Gender = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                size.Category = row.ItemArray.Length >= 2 ? row.ItemArray[1].ToString().Trim() : "";
                                size.SizeName = row.ItemArray.Length >= 3 ? row.ItemArray[2].ToString().Trim() : "";
                                size.SizeTitle = row.ItemArray.Length >= 4 ? row.ItemArray[3].ToString().Trim() : "";
                                size.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                sizeList.Add(size);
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

                    if (sizeList.Count != 0)
                    {
                        return Result(
                            await _sizeService
                                .ImportSizeAsync(sizeList));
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
