using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;
using Rishvi.Modules.EbayScrapeSettings.Services;

namespace Rishvi.Modules.EbayScrapeSettings.Api;

/// <summary>
/// Controller for handling import and export of eBay scrape settings.
/// </summary>
[Route("api/ebay-scrape-setting-import-export")]
public class EbayScrapeSettingImportExportController : BaseController
{
    private readonly IEbayScrapeSettingAdminService _ebayScrapeSettingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbayScrapeSettingImportExportController"/> class.
    /// </summary>
    /// <param name="ebayScrapeSettingService">The eBay scrape setting service.</param>
    public EbayScrapeSettingImportExportController(
        IEbayScrapeSettingAdminService ebayScrapeSettingService)
    {
        _ebayScrapeSettingService = ebayScrapeSettingService;
    }

    /// <summary>
    /// Imports eBay scrape settings from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The uploaded file containing eBay scrape settings.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-ebay-scrape-setting")]
    public async Task<IActionResult> Add([FromForm] EbayScrapeSettingImportDto upload)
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

                    List<EbayScrapeSettingImportCreateDto> ebayScrapeSettingList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                EbayScrapeSettingImportCreateDto ebayScrapeSetting = new();

                                ebayScrapeSetting.ProductSearchText = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                ebayScrapeSetting.NoOfRecordsSave = row.ItemArray.Length >= 2 ? Convert.ToInt32(row.ItemArray[1].ToString().Trim()) : 0;
                                ebayScrapeSetting.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                ebayScrapeSettingList.Add(ebayScrapeSetting);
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

                    if (ebayScrapeSettingList.Count != 0)
                    {
                        return Result(
                            await _ebayScrapeSettingService
                                .ImportEbayScrapeSettingAsync(ebayScrapeSettingList));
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
