using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Services;

namespace Rishvi.Modules.BrandLookupPercentages.Api;

/// <summary>
/// Controller for managing sold prices by brand and eBay.
/// </summary>
[Route("api/price-sold")]
public class PriceSoldControllerController : BaseController
{
	private readonly IPriceSoldSuggestionService _priceSoldSuggestionService;

	/// <summary>
	/// Initializes a new instance of the <see cref="PriceSoldControllerController"/> class.
	/// </summary>
	/// <param name="priceSoldSuggestionService">The price sold suggestion service.</param>
	public PriceSoldControllerController(
		IPriceSoldSuggestionService priceSoldSuggestionService)
	{
		_priceSoldSuggestionService = priceSoldSuggestionService;
	}

	/// <summary>
	/// Gets the sold price by brand and eBay based on the provided filter.
	/// </summary>
	/// <param name="dto">The filter criteria.</param>
	/// <returns>The sold price by brand and eBay.</returns>
	[HttpPost("get-sold-price-by-brand-and-ebay")]
	[AuthorizeApiAdminUser()]
	public async Task<IActionResult> GetSoldPriceByBrandAndEbay([FromBody] PriceSoldFilterDto dto)
	{
		return Result(await _priceSoldSuggestionService.GetSoldPriceByBrandAndEbay(dto));
	}
}
