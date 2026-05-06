using Rishvi.Modules.EbayScrapeSettings.Models;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.Validators;

public class EbayScrapeSettingCreateValidator : RishviAbstractValidator<EbayScrapeSettingCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public EbayScrapeSettingCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.ProductSearchText)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ProductSearchText)
            .WithMessage("Ebay Scrape Setting is already exist");

    }

    private async Task<bool> ProductSearchText(EbayScrapeSettingCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayScrapeSetting>()
            .AnyAsync(s => s.ProductSearchText == dto.ProductSearchText, cancellation);

        return !result;
    }
}
