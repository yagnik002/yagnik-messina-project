using FluentValidation.Results;

using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class FeaturesTypeEditValidator : RishviAbstractValidator<FeaturesTypeEditDto>
{
    private readonly IRepository<FeaturesType> _featuresTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FeaturesTypeEditValidator(
        IRepository<FeaturesType> featuresTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _featuresTypeRepository = featuresTypeRepository;
        _unitOfWork = unitOfWork;

        RuleFor(v => v.FeatureName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(ValidateEbayCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(ValidateFeaturesName)
            .WithMessage("Feature Name is already exist");
    }

    private async Task<bool> ValidateCategoryId(FeaturesTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2,cancellation);

        return result;
    }

    private async Task<bool> ValidateEbayCategoryId(FeaturesTypeEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId,cancellation);

        return result;
    }
    private async Task<bool> ValidateFeaturesName(FeaturesTypeEditDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<FeaturesType>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.FeatureName == dto.FeatureName,cancellation);

        return !result;
    }

    protected override bool PreValidate(ValidationContext<FeaturesTypeEditDto> context, ValidationResult result)
    {
        var entity = _featuresTypeRepository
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
