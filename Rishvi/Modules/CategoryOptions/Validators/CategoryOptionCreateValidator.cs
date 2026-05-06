using Rishvi.Modules.CategoryOptions.Models.DTOs;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.CategoryOptions.Models;

namespace Rishvi.Modules.CategoryOptions.Validators;

public class CategoryOptionCreateValidator : RishviAbstractValidator<CategoryOptionCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryOptionCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.CategoryOptionName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v)
            .MustAsync(ValidateUniqueName)
            .WithMessage("Category Option name is already exist");

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

    }

    private async Task<bool> ValidateCategoryId(CategoryOptionCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .Where(s => dto.CategoryId.Contains(s.Id) && s.LookUpMasterId == 2)
            .ToListAsync(cancellation);

        if (result.Count == dto.CategoryId.Count)
            return true;
        else
            return false;
    }

    private async Task<bool> ValidateUniqueName(CategoryOptionCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<CategoryOption>()
            .Where(s => s.CategoryOptionName == dto.CategoryOptionName)
            .ToListAsync(cancellation);

        if (result.Count == 0)
            return true;
        else
            return false;
    }

}
