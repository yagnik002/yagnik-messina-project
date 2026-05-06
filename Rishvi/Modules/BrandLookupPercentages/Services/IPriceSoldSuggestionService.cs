using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Services;

/// <summary>
/// Service for handling price sold suggestion.
/// </summary>
public interface IPriceSoldSuggestionService
{
    Task<Result> GetSoldPriceByBrandAndEbay(
        PriceSoldFilterDto dto);
}
