using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.Validators;


public class TiktokEditValidator : RishviAbstractValidator<TiktokEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public TiktokEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.CategoryName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(500);

        RuleFor(v => v)
            .MustAsync(CategoryName)
            .WithMessage("CategoryName is already exist");
    }

    private async Task<bool> CategoryName(TiktokEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.TiktokCategory>()
            .AnyAsync(s =>
                s.Id != dto.Id
                && s.CategoryName == dto.CategoryName, cancellation);

        return !result;
    }
}
