using Rishvi.Modules.Tiktok.Models.DTOs;

namespace Rishvi.Modules.Tiktok.Validators;

public class TiktokCreateValidator : RishviAbstractValidator<TiktokCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public TiktokCreateValidator(IUnitOfWork unitOfWork)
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

    private async Task<bool> CategoryName(TiktokCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.TiktokCategory>()
            .AnyAsync(s => s.CategoryName == dto.CategoryName, cancellation);

        return !result;
    }
}
