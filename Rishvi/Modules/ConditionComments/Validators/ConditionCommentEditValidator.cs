using Rishvi.Modules.ConditionComments.Models;
using Rishvi.Modules.ConditionComments.Models.DTOs;

namespace Rishvi.Modules.ConditionComments.Validators;

public class ConditionCommentEditValidator : RishviAbstractValidator<ConditionCommentEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public ConditionCommentEditValidator(IUnitOfWork unitOfWork)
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

    private async Task<bool> ConditionCommentName(ConditionCommentEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<ConditionComment>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.ConditionCommentName == dto.ConditionCommentName,cancellation);

        return !result;
    }
}
