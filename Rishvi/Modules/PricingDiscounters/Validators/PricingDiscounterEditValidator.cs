using Rishvi.Modules.PricingDiscounters.Models.DTOs;

namespace Rishvi.Modules.PricingDiscounters.Validators;

public class PricingDiscounterEditValidator : RishviAbstractValidator<PricingDiscounterEditDto>
{

    public PricingDiscounterEditValidator()
    {

        RuleFor(v => v.Id)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.ReduceByPercentage)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.IncreaseByPercentage)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.IncreaseByEveryWeeks)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.BestOfferAcceptPercentage)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.ExceptionList)
            .NotNull()
            .Must(list => list != null && list.Count > 0)
            .WithMessage("Add at least one SKU.");
    }
}
