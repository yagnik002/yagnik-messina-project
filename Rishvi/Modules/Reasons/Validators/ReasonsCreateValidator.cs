using Rishvi.Modules.Reasons.Models;
using Rishvi.Modules.Reasons.Models.DTOs;

namespace Rishvi.Modules.Reasons.Validators;

public class ReasonsCreateValidator : RishviAbstractValidator<ReasonsCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public ReasonsCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Reason)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(Reason)
            .WithMessage("Reason already exist");
    }

    private async Task<bool> Reason(
        ReasonsCreateDto dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<Reason>()
            .AnyAsync(s => s.ReasonName == dto.Reason, cancellationToken: cancellation);

        return !result;
    }
}
