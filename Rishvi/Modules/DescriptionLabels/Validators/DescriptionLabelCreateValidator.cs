using Rishvi.Modules.DescriptionLabels.Models;
using Rishvi.Modules.DescriptionLabels.Models.DTOs;

namespace Rishvi.Modules.DescriptionLabels.Validators;

public class DescriptionLabelCreateValidator : RishviAbstractValidator<DescriptionLabelCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public DescriptionLabelCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.DescriptionLabelName)
            .NotEmpty()
            .NotNull()
            .MaximumLength(100);

        RuleFor(v => v)
            .MustAsync(DescriptionLabelName)
            .WithMessage("Description Label is already exist");
    }

    private async Task<bool> DescriptionLabelName(DescriptionLabelCreateDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<DescriptionLabel>()
            .AnyAsync(s => s.DescriptionLabelName == dto.DescriptionLabelName, cancellation);

        return !result;
    }
}
