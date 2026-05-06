using Rishvi.Modules.ImageProcessingSettings.Models;
using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.Validators;

public class CreateImageProcessingSettingRequestValidator : RishviAbstractValidator<CreateImageProcessingSettingRequest>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateImageProcessingSettingRequestValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.ImageNumber)
            .NotEmpty()
            .WithMessage("ImageNumber is required")
            .GreaterThan(0)
            .WithMessage("ImageNumber must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("ImageNumber must be less than or equal to 100");

        RuleFor(v => v.ImageProcessingModelId)
            .NotEmpty()
            .WithMessage("ImageProcessingModelId is required");
        
        RuleFor(v => v.OperationType)
            .IsInEnum()
            .WithMessage("OperationType is required");
        
        RuleFor(v => v.ImageType)
            .IsInEnum()
            .WithMessage("ImageType is required");
        
        RuleFor(v => v.SourceImageType)
            .NotNull()
            .When(v => v.ImageType == ImageTypeEnum.EnhanceImage)
            .WithMessage("SourceImageType is required when ImageType is Enhance");

        RuleFor(v => v.SourceImageType)
            .IsInEnum()
            .When(v => v.ImageType == ImageTypeEnum.EnhanceImage)
            .WithMessage("SourceImageType must be a valid enum value when ImageType is Enhance");
        
        RuleFor(v => v.Prompt)
            .NotEmpty()
            .WithMessage("Prompt is required");
        
        RuleFor(v => v.ImageNumberToReplaceWith)
            .GreaterThan(0)
            .WithMessage("ImageNumber must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("ImageNumber must be less than or equal to 100");

        RuleFor(v => v)
            .MustAsync(HaveUniqueImageNumber)
            .WithMessage("Given image processing setting already exist");
    }

    private async Task<bool> HaveUniqueImageNumber(
        CreateImageProcessingSettingRequest dto,
        CancellationToken cancellation)
    {
        var result = await _unitOfWork
            .Context.Set<ImageProcessingSetting>()
            .AnyAsync(s => 
                s.ImageNumber == dto.ImageNumber && 
                s.ImageType == dto.ImageType &&
                   (
                       (s.CategoryId == null && dto.CategoryId == null) ||
                       (s.CategoryId != null && s.CategoryId == dto.CategoryId)
                   ), cancellationToken: cancellation);

        return !result;
    }
}
