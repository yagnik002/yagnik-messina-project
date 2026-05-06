using FluentValidation.Results;

using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;

using ValidationFailure = FluentValidation.Results.ValidationFailure;

namespace Rishvi.Modules.BrandLookupPercentages.Validators;

public class BrandLookupPercentageEditValidator : RishviAbstractValidator<BrandLookupPercentageEditDto>
{

	private readonly IRepository<BrandLookupPercentage> _brandLookupPercentageRepository;

	public BrandLookupPercentageEditValidator(
		IRepository<BrandLookupPercentage> brandLookupPercentageRepository)
	{
		_brandLookupPercentageRepository = brandLookupPercentageRepository;

		RuleFor(v => v.Percentage).GreaterThan(0);
	}

	protected override bool PreValidate(ValidationContext<BrandLookupPercentageEditDto> context, ValidationResult result)
	{
		var entity = _brandLookupPercentageRepository.AsNoTracking()
			.FirstOrDefault(s => s.Id == context.InstanceToValidate.Id);

		if (entity.IsNull())
		{
			result.Errors.Add(new ValidationFailure("", Messages.RecordNotFound));
			return false;
		}

		return true;
	}
}
