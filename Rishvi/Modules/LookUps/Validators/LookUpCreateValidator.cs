using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.LookUps.Models.DTOs;

namespace Rishvi.Modules.LookUps.Validators;

public class LookUpCreateValidator : RishviAbstractValidator<LookUpCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public LookUpCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.LookUpMasterId)
            .GreaterThan(0);

        RuleFor(v => v.BrandName)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ValidateBrandName)
            .WithMessage("Already exist");
    }

    private async Task<bool> ValidateBrandName(LookUpCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<LookUp>()
            .AnyAsync(s =>
                s.LookUpMasterId == dto.LookUpMasterId
                && s.BrandName == dto.BrandName, cancellation);

        return !result;
    }
}
