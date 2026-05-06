namespace Rishvi.Modules.BrandLookupPercentages.Services;

using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.LookUps.Models;


/// <summary>
/// Service for handling price sold suggestion.
/// </summary>
public class PriceSoldSuggestionService : IPriceSoldSuggestionService
{
    private readonly IRepository<PriceSoldSuggestion> _priceSoldSuggestionRepository;
    private readonly IRepository<GeneralSettings> _generalSettings;
    private readonly IRepository<BrandLookupPercentage> _brandLookupPercentageRepository;
    private readonly IRepository<LookUp> _lookupRepository;
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;

    public PriceSoldSuggestionService(
        IRepository<PriceSoldSuggestion> priceSoldSuggestionRepository,
        IRepository<GeneralSettings> generalSettings,
        IRepository<BrandLookupPercentage> brandLookupPercentageRepository,
        IRepository<LookUp> lookupRepository,
        IRepository<EbayCategory> ebayCategoryRepository)
    {
        _priceSoldSuggestionRepository = priceSoldSuggestionRepository;
        _generalSettings = generalSettings;
        _brandLookupPercentageRepository = brandLookupPercentageRepository;
        _lookupRepository = lookupRepository;
        _ebayCategoryRepository = ebayCategoryRepository;
    }

    /// <summary>
    /// Get sold price by brand and ebay category.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> GetSoldPriceByBrandAndEbay(PriceSoldFilterDto dto)
    {
        if (dto == null)
        {
            return await new Result()
                .SetErrorAsync("Filter data is required.");
        }

        var ebayCategory = _ebayCategoryRepository
            .AsNoTracking()
            .FirstOrDefault(f => f.Id == dto.EbayCategoryId);

        if (ebayCategory == null)
        {
            return await new Result()
                .SetErrorAsync("Invalid eBay category.");
        }

        var brand = _lookupRepository
            .AsNoTracking()
            .FirstOrDefault(f => f.Id == dto.BrandId);

        if (brand == null)
        {
            return await new Result()
                .SetErrorAsync("Invalid brand.");
        }

        var soldPrice = _priceSoldSuggestionRepository
            .AsNoTracking()
            .FirstOrDefault(f =>
                f.Brand == brand.BrandName &&
                f.EbayCategory == ebayCategory.EbayCategoryCode);

        if (soldPrice == null)
        {
            return await new Result()
                .SetErrorAsync("No sold price suggestion found.");
        }

        var avgSoldPrice = Convert.ToDecimal(soldPrice.AvgPriceSold);
        var avgRetailPrice = Convert.ToDecimal(soldPrice.AvgPriceRetail);

        var brandPercentage = _brandLookupPercentageRepository
            .AsNoTracking()
            .FirstOrDefault(f => f.BrandId == brand.Id);

        var generalSettings = _generalSettings
            .AsNoTracking()
            .FirstOrDefault(x => x.Key == "RECOMMENDED_PRICE");

        var recommendedPriceSettings = generalSettings?.Value;
        var recommendedPrice = Convert.ToDecimal(recommendedPriceSettings);

        var percentage = brandPercentage?.Percentage ?? recommendedPrice;

        var data = new AvgSoldPriceDto
        {
            AvgSoldPrice = Math.Round(avgSoldPrice, 2),
            AvgRetailPrice = Math.Round(avgRetailPrice, 2),
            RecommendedPrice = Math.Round(avgSoldPrice * (percentage / 100), 2)
        };

        return await new Result()
            .SetDataAsync(data);
    }
}
