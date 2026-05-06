using Rishvi.Modules.Core.Services;

namespace Rishvi.Modules.Core.Api;

/// <summary>
/// Controller for exporting data.
/// </summary>
[Route("api/export")]
public class ExportController : BaseController
{
    private readonly IExportService _exportService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportController"/> class.
    /// </summary>
    /// <param name="webHostEnvironment">The web host environment.</param>
    /// <param name="exportService">The export service.</param>
    public ExportController(IWebHostEnvironment webHostEnvironment,
        IExportService exportService)
    {
        _exportService = exportService;
    }

    /// <summary>
    /// Exports data for the specified module and lookup master ID.
    /// </summary>
    /// <param name="module">The module to export data from.</param>
    /// <param name="lookUpMasterId">The lookup master ID (optional).</param>
    /// <returns>The result of the export operation.</returns>
    [Route("{module}/{lookUpMasterId}")]
    [HttpGet]
    public IActionResult ExportData(string module, int lookUpMasterId = 0)
    {
        return Result(_exportService.ExportDataAsync(module, lookUpMasterId, HttpContext.Request.Headers));
    }
}
