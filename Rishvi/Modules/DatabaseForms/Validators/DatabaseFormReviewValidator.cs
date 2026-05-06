using FluentValidation.Results;

using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Validators;

public class DatabaseFormReviewValidator : RishviAbstractValidator<ReviewDateDto>
{
    private readonly IRepository<DatabaseForm> _databaseFormRepository;

    public DatabaseFormReviewValidator(
        IRepository<DatabaseForm> databaseFormRepository)
    {
        _databaseFormRepository = databaseFormRepository;

        RuleFor(v => v.DatabaseFormTitle)
            .NotEmpty()
            .MaximumLength(75)
            .WithMessage("The length of 'Title' must be 75 characters or fewer.");

        RuleFor(v => v.SKU)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v.BrandId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'Brand' must not be empty.");

        RuleFor(v => v.GenderId)
            .NotEmpty();

        RuleFor(v => v.CategoryId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'Category' must not be empty.");

        RuleFor(v => v.EbayCategoryId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'EbayCategory' must not be empty.");

        RuleFor(v => v.SizeId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'Size' must not be empty.");

        RuleFor(v => v.ConditionId)
            .NotEmpty()
            .WithMessage("'Condition' must not be empty.");

        RuleFor(v => v.Price)
            .NotEmpty()
            .NotNull();

        RuleFor(v => v.ItemTypeId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'ItemType' must not be empty.");

        RuleFor(v => v.ColourId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'Colour' must not be empty.");

        RuleFor(v => v.ConsignmentId)
            .MaximumLength(500);

        RuleFor(v => v.UPC)
            .MaximumLength(500);

        RuleFor(v => v.Quantity)
            .GreaterThan(0);

        RuleFor(v => v.SKU)
            .NotEmpty()
            .NotNull()
            .MustAsync(UniqueSKU)
            .WithMessage("This 'SKU' is already used.")
            .MaximumLength(500);
    }

    private async Task<bool> UniqueSKU(ReviewDateDto dto, string SKU, CancellationToken cancellation)
    {
        var result = await _databaseFormRepository
            .AsNoTracking()
            .AnyAsync(s => s.Id != dto.Id && s.SKU == SKU, cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<ReviewDateDto> context, ValidationResult result)
    {
        var entity = _databaseFormRepository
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
