using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Types.Models;
using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Validators;

public class FeaturesTypeCreateValidator : RishviAbstractValidator<FeaturesTypeCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public FeaturesTypeCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.FeatureName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'Category'.");

        RuleFor(v => v)
            .MustAsync(ValidateEbayCategoryId)
            .WithMessage("Invalid 'Ebay Category'.");

        RuleFor(v => v)
            .MustAsync(ValidateFeaturesName)
            .WithMessage("Feature Name is already exist");

    }

    private async Task<bool> ValidateCategoryId(FeaturesTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2,cancellation);

        return result;
    }

    private async Task<bool> ValidateEbayCategoryId(FeaturesTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s => s.Id == dto.EbayCategoryId,cancellation);

        return result;
    }
    private async Task<bool> ValidateFeaturesName(FeaturesTypeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<FeaturesType>()
            .AnyAsync(s =>
                s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryId == dto.EbayCategoryId
                && s.FeatureName == dto.FeatureName,cancellation);

        return !result;
    }
}
