using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

namespace Rishvi.Modules.BrandLookupPercentages.Validators;

public class BrandLookupPercentageCreateValidator : RishviAbstractValidator<BrandLookupPercentageCreateDto>
{
	public BrandLookupPercentageCreateValidator()
	{
		RuleFor(v => v.Percentage).GreaterThan(0);
	}
}
