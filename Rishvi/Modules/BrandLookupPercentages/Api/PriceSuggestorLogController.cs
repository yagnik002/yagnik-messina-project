using Rishvi.Modules.BrandLookupPercentages.Data.Permissions;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.Modules.BrandLookupPercentages.Api;

/// <summary>
/// Controller for managing price suggestor logs.
/// </summary>
[Route("api/price-suggestor-sync-log")]
public class PriceSuggestorLogController : BaseController
{
    private readonly IPriceSuggestorLogService _priceSuggestorLogService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PriceSuggestorLogController"/> class.
    /// </summary>
    /// <param name="priceSuggestorLogService">The price suggestor log service.</param>
    public PriceSuggestorLogController(
        IPriceSuggestorLogService priceSuggestorLogService)
    {
        _priceSuggestorLogService = priceSuggestorLogService;
    }

    /// <summary>
    /// Gets a list of price suggestor logs based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of price suggestor logs.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [PriceSuggestorLogPermission.List])]
    public async Task<IActionResult> Get([FromQuery] PriceSuggestorLogFilterDto dto)
    {
        return Result(await _priceSuggestorLogService.ListAsync(dto));
    }
}
