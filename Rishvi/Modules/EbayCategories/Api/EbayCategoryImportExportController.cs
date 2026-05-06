using ExcelDataReader;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EbayCategories.Services;
using Rishvi.Modules.EbayCategories.Models.DTOs;

namespace Rishvi.Modules.EbayCategories.Api;

/// <summary>
/// Controller for handling eBay category import and export operations.
/// </summary>
[Route("api/ebay-category-import-export")]
public class EbayCategoryImportExportController : BaseController
{
    private readonly IEbayCategoryAdminService _ebayCategoryService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbayCategoryImportExportController"/> class.
    /// </summary>
    /// <param name="ebayCategoryService">The eBay category admin service.</param>
    public EbayCategoryImportExportController(
        IEbayCategoryAdminService ebayCategoryService)
    {
        _ebayCategoryService = ebayCategoryService;
    }

    /// <summary>
    /// Imports eBay categories from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-ebay-category")]
    public async Task<IActionResult> Add([FromForm] EbayCategoryImportDto upload)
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

                    List<EbayCategoryImportCreateDto> ebayCategoryList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                EbayCategoryImportCreateDto ebayCategory = new();

                                ebayCategory.Gender = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                ebayCategory.Category = row.ItemArray.Length >= 2 ? row.ItemArray[1].ToString().Trim() : "";
                                ebayCategory.EbayCategoryName = row.ItemArray.Length >= 3 ? row.ItemArray[2].ToString().Trim() : "";
                                ebayCategory.EbayCategoryCode = row.ItemArray.Length >= 4 ? row.ItemArray[3].ToString().Trim() : "";
                                ebayCategory.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                ebayCategoryList.Add(ebayCategory);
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

                    if (ebayCategoryList.Count != 0)
                    {
                        return Result(
                            await _ebayCategoryService
                                .ImportEbayCategoryAsync(ebayCategoryList));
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
