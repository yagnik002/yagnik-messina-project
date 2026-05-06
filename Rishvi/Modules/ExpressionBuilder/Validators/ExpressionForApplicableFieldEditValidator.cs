using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Validators;

public class ExpressionForApplicableFieldEditValidator : RishviAbstractValidator<ExpressionForApplicableFieldEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public ExpressionForApplicableFieldEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ExpressionForApplicableFieldName)
            .WithMessage("Expression For Applicable Field is already exist");
    }

    private async Task<bool> ExpressionForApplicableFieldName(ExpressionForApplicableFieldEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<ExpressionForApplicableField>()
        .AnyAsync(s =>
            s.Id != dto.Id
            && s.Name == dto.Name, cancellation);

        return !result;
    }
}
