using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

namespace Rishvi.Modules.ExpressionBuilder.Validators;

public class ExpressionForCreateValidator : RishviAbstractValidator<ExpressionForCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public ExpressionForCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(ExpressionForName)
            .WithMessage("Expression For is already exist");

    }

    private async Task<bool> ExpressionForName(ExpressionForCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<ExpressionFor>()
            .AnyAsync(s => s.Name == dto.Name, cancellation);

        return !result;
    }
}
