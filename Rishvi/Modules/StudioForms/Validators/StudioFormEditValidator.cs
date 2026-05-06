using FluentValidation.Results;

using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Validators;

public class StudioFormEditValidator : RishviAbstractValidator<StudioFormEditDto>
{
    private readonly IRepository<StudioForm> _studioFormRepository;

    public StudioFormEditValidator(
        IRepository<StudioForm> studioFormRepository)
    {
        _studioFormRepository = studioFormRepository;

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

    private async Task<bool> UniqueSKU(StudioFormEditDto dto, string SKU, CancellationToken cancellation)
    {
        var result = await _studioFormRepository
            .AsNoTracking()
            .AnyAsync(s => s.Id != dto.Id && s.SKU == SKU, cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<StudioFormEditDto> context, ValidationResult result)
    {
        var entity = _studioFormRepository
            .AsNoTracking()
            .FirstOrDefault(s => s.Id == context.InstanceToValidate.Id);

        if (entity.IsNull())
        {
            result.Errors.Add(new ValidationFailure("", Messages.RecordNotFound));
            return false;
        }

        return true;
    }
}
