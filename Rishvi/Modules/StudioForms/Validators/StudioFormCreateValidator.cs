
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Validators;

public class StudioFormCreateValidator : RishviAbstractValidator<StudioFormCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public StudioFormCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.UserId)
            .NotEmpty();

        RuleFor(v => v.StudioId)
            .NotEmpty();

        RuleFor(v => v.CategoryId)
            .NotEmpty();

        RuleFor(v => v.ConditionId)
            .NotEmpty();

        RuleFor(v => v.GenderId)
            .NotEmpty();

        RuleFor(v => v.SKU)
            .NotEmpty()
            .NotNull()
            .MustAsync(UniqueSKU)
            .WithMessage("This 'SKU' is already used.")
            .MaximumLength(500);

        RuleFor(v => v.ConsignmentId)
            .MaximumLength(500);

        RuleFor(v => v.UPC)
            .MaximumLength(500);

        RuleFor(v => v.Quantity)
            .GreaterThan(0);

        RuleFor(v => v.ConditionComment)
            .MaximumLength(5000);
    }

    private async Task<bool> UniqueSKU(string SKU, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<StudioForm>()
            .AnyAsync(s => s.SKU == SKU, cancellationToken: cancellation);

        return !result;
    }
}
