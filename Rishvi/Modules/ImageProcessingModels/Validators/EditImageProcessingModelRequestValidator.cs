using Rishvi.Modules.ImageProcessingModels.Models;
using Rishvi.Modules.ImageProcessingModels.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.Validators;

public class EditImageProcessingModelRequestValidator : RishviAbstractValidator<EditImageProcessingModelRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public EditImageProcessingModelRequestValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .WithMessage("Name is required");
        
        RuleFor(v => v.Path)
            .NotEmpty()
            .WithMessage("Path is required");
        
        RuleFor(v => v.GuidanceScale)
            .GreaterThan(0)
            .When(v => v.GuidanceScale.HasValue)
            .WithMessage("GuidanceScale must be greater than 0");

        RuleFor(v => v.Description)
            .MaximumLength(1000)
            .WithMessage("Description must not exceed 1000 characters");

        RuleFor(v => v)
            .MustAsync(HaveUniqueName)
            .WithMessage("Given image processing model already exist");
    }

    private async Task<bool> HaveUniqueName(
        EditImageProcessingModelRequest dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<ImageProcessingModel>()
            .AnyAsync(s => s.Id != dto.Id && s.Name == dto.Name, cancellationToken: cancellation);

        return !result;
    }
}
