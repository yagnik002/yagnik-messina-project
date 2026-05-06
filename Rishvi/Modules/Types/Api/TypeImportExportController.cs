using ExcelDataReader;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Services;

namespace Rishvi.Modules.Types.Api;

/// <summary>
/// Controller for handling type import and export operations.
/// </summary>
[Route("api/type-import-export")]
public class TypeImportExportController : BaseController
{
    private readonly ITypeImportExportService _typeImportExportService;

    /// <summary>
    /// Initializes a new instance of the <see cref="TypeImportExportController"/> class.
    /// </summary>
    /// <param name="typeImportExportService">The service for type import and export operations.</param>
    public TypeImportExportController(
        ITypeImportExportService typeImportExportService)
    {
        _typeImportExportService = typeImportExportService;
    }

    /// <summary>
    /// Imports all types by name from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file and import type.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-all-type-by-name")]
    public async Task<IActionResult> Add([FromForm] TypeImportDto upload)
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

                    List<TypeImportCreateDto> typeList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                TypeImportCreateDto type = new();

                                type.Gender = row.ItemArray.Length >= 1 ? row.ItemArray[0].ToString().Trim() : "";
                                type.Category = row.ItemArray.Length >= 2 ? row.ItemArray[1].ToString().Trim() : "";
                                type.EbayCategory = row.ItemArray.Length >= 3 ? row.ItemArray[2].ToString().Trim() : "";
                                type.TypeName = row.ItemArray.Length >= 4 ? row.ItemArray[3].ToString().Trim() : "";
                                type.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                typeList.Add(type);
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

                    if (typeList != null && typeList.Count != 0)
                    {
                        return Result(
                            await _typeImportExportService
                                .ImportTypeAsync(typeList, upload.ImportTypeEnum));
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
