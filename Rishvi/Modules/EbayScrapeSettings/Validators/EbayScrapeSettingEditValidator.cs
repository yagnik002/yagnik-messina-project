using Rishvi.Modules.EbayScrapeSettings.Models;
using Rishvi.Modules.EbayScrapeSettings.Models.DTOs;

namespace Rishvi.Modules.EbayScrapeSettings.Validators;


public class EbayScrapeSettingEditValidator : RishviAbstractValidator<EbayScrapeSettingEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public EbayScrapeSettingEditValidator(IUnitOfWork unitOfWork)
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

    private async Task<bool> ProductSearchText(EbayScrapeSettingEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayScrapeSetting>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.ProductSearchText == dto.ProductSearchText, cancellation);

        return !result;
    }
}
