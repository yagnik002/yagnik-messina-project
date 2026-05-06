using ExcelDataReader;

using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;
using Rishvi.Modules.Core.Helpers;

namespace Rishvi.Modules.BrandLookupPercentages.Api;

/// <summary>
/// Controller for handling import and export of price suggestions.
/// </summary>
[Route("api/price-suggestions-import-export")]
public class PriceSuggestionsImportExportController : BaseController
{
    private readonly IBrandLookupPercentageService _brandLookupPercentageService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PriceSuggestionsImportExportController"/> class.
    /// </summary>
    /// <param name="brandLookupPercentageService">The brand lookup percentage service.</param>
    public PriceSuggestionsImportExportController(
        IBrandLookupPercentageService brandLookupPercentageService)
    {
        _brandLookupPercentageService = brandLookupPercentageService;
    }

    /// <summary>
    /// Imports price suggestions from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-price-suggestion")]
    public async Task<IActionResult> Add([FromForm] PriceSuggestionImportDto upload)
    {
        try
        {
            
            if (upload == null || upload.ImportFile == null || upload.ImportFile.Length == 0)
                return Result(await new Result().SetErrorAsync("Please upload .xlsx file."));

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

                    List<PriceSuggestionImportCreateDto> priceSuggestionList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                PriceSuggestionImportCreateDto priceSuggestion = new();

                                
                                priceSuggestion.BrandName = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                priceSuggestion.Percentage = row.ItemArray.Length >= 2 ? row.ItemArray[1].ToString().Trim() : "";
                                priceSuggestion.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                priceSuggestionList.Add(priceSuggestion);
                            }
                            catch (Exception innerEx)
                            {
                                
                                Console.WriteLine($"Error processing row: {innerEx.Message}");
                            }
                        }
                    }
                    catch (Exception outerEx)
                    {
                        
                        Console.WriteLine($"Error processing the data table: {outerEx.Message}");
                    }

                    
                    if (priceSuggestionList.Count > 0)
                    {
                        return Result(await _brandLookupPercentageService.ImportPriceSuggestionAsync(priceSuggestionList));
                    }
                    else
                    {
                        return Result(new Result().SetError("Uploaded file has no data."));
                    }
                }
            }
            else
            {
                return Result(new Result().SetError("Please upload .xlsx file."));
            }
        }
        catch (Exception ex)
        {
            
            Console.WriteLine($"Error during file import: {ex.Message}");
            return Result(new Result().SetError(ex.Message));
        }
    }

}
