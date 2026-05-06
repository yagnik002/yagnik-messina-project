namespace Rishvi.Modules.Core.Services;

/// <summary>
/// Defines a service for exporting data.
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Exports data asynchronously based on the specified module and lookup master ID.
    /// </summary>
    /// <param name="module">The module from which data is to be exported.</param>
    /// <param name="lookUpMasterId">The ID of the lookup master.</param>
    /// <param name="header">The header dictionary containing additional request headers.</param>
    /// <returns>A task that represents the asynchronous export operation. The task result contains a <see cref="Result"/> object.</returns>
    Task<Result> ExportDataAsync(string module, int lookUpMasterId, IHeaderDictionary header);
}
