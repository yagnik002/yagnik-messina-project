using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.EbayCategories.Models.DTOs;
using Rishvi.Modules.LookUps.Models;

namespace Rishvi.Modules.EbayCategories.Validators;

public class EbayCategoryCreateValidator : RishviAbstractValidator<EbayCategoryCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public EbayCategoryCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.EbayCategoryCode)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v.EbayCategoryName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

        RuleFor(v => v)
            .MustAsync(EbayCategoryName)
            .WithMessage("Ebay Category is already exist");

    }

    private async Task<bool> ValidateCategoryId(EbayCategoryCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2, cancellation);
        return result;
    }

    private async Task<bool> EbayCategoryName(EbayCategoryCreateDto dto, CancellationToken cancellation)
    {

        var result = await _unitOfWork.Context.Set<EbayCategory>()
            .AnyAsync(s =>
                s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.EbayCategoryName == dto.EbayCategoryName, cancellation);

        return !result;
    }
}
