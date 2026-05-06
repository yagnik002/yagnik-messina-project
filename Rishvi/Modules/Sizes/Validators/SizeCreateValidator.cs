using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.Sizes.Models;
using Rishvi.Modules.Sizes.Models.DTOs;

namespace Rishvi.Modules.Sizes.Validators;

public class SizeCreateValidator : RishviAbstractValidator<SizeCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public SizeCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.SizeName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateSizeName)
            .WithMessage("Size is already exist");

        RuleFor(v => v)
            .MustAsync(ValidateCategoryId)
            .WithMessage("Invalid 'CategoryId'.");

    }

    private async Task<bool> ValidateCategoryId(SizeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s => s.Id == dto.CategoryId && s.LookUpMasterId == 2, cancellation);

        return result;
    }

    private async Task<bool> ValidateSizeName(SizeCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Size>()
            .AnyAsync(s =>
                s.GenderId == dto.GenderId
                && s.CategoryId == dto.CategoryId
                && s.SizeName == dto.SizeName, cancellation);

        return !result;
    }
}
