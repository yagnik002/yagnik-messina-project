using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Services;

/// <summary>
/// Service for handling price suggestor log.
/// </summary>
public interface IPriceSuggestorLogService
{
    Task<Result> ListAsync(
        PriceSuggestorLogFilterDto dto);
}
