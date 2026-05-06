using ExcelDataReader;
using Rishvi.Modules.DescriptionLabels.Models.DTOs;
using Rishvi.Modules.DescriptionLabels.Services;
using Rishvi.Modules.Core.Helpers;

namespace Rishvi.Modules.DescriptionLabels.Api;

/// <summary>
/// Controller for handling import and export of description labels.
/// </summary>
[Route("api/description-label-import-export")]
public class DescriptionLabelImportExportController : BaseController
{
    private readonly IDescriptionLabelAdminService _descriptionLabelService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DescriptionLabelImportExportController"/> class.
    /// </summary>
    /// <param name="descriptionLabelService">The description label service.</param>
    public DescriptionLabelImportExportController(
        IDescriptionLabelAdminService descriptionLabelService)
    {
        _descriptionLabelService = descriptionLabelService;
    }

    /// <summary>
    /// Imports description labels from an uploaded .xlsx file.
    /// </summary>
    /// <param name="upload">The DTO containing the uploaded file.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the import operation.</returns>
    [HttpPost, Route("import-description-label")]
    public async Task<IActionResult> Add([FromForm] DescriptionLabelImportDto upload)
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

                    List<DescriptionLabelImportCreateDto> descriptionLabelList = new();

                    try
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            try
                            {
                                DescriptionLabelImportCreateDto descriptionLabel = new();

                                descriptionLabel.DescriptionLabelName = row.ItemArray.Length >= 1 ? row.ItemArray[0]?.ToString()?.Trim() : "";
                                descriptionLabel.Size = row.ItemArray.Length >= 2 ? row.ItemArray[1]?.ToString()?.Trim() : "";
                                descriptionLabel.CreatedById = DeserializeToken.GetLoggedInUserId(HttpContext.Request.Headers);

                                descriptionLabelList.Add(descriptionLabel);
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

                    if (descriptionLabelList.Count > 0)
                    {
                        return Result(
                            await _descriptionLabelService
                                .ImportDescriptionLabelAsync(descriptionLabelList));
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
