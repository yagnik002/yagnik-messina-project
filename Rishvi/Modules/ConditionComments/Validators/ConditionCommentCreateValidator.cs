using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.Validators;

public class ConditionCommentCreateValidator : RishviAbstractValidator<ConditionCommentCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public ConditionCommentCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.ConditionCommentName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ConditionCommentName)
            .WithMessage("Condition comment is already exist");

    }

    private async Task<bool> ConditionCommentName(ConditionCommentCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<ConditionComment>()
            .AnyAsync(s => s.ConditionCommentName == dto.ConditionCommentName,cancellation);

        return !result;
    }
}
