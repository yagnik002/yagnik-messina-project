using Rishvi.Modules.ImageProcessingSettings.Models;
using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.Validators;

public class EditImageProcessingSettingRequestValidator : RishviAbstractValidator<EditImageProcessingSettingRequest>
{
    public EditImageProcessingSettingRequestValidator()
    {
        RuleFor(v => v.ImageProcessingModelId)
            .NotEmpty()
            .WithMessage("ImageProcessingModelId is required");
        
        RuleFor(v => v.OperationType)
            .IsInEnum()
            .WithMessage("AddOrReplace is required");
        
        RuleFor(v => v.Prompt)
            .NotEmpty()
            .WithMessage("Prompt is required");
        
        RuleFor(v => v.SourceImageType)
            .NotNull()
            .When(v => v.ImageType == ImageTypeEnum.EnhanceImage)
            .WithMessage("SourceImageType is required when ImageType is Enhance");

        RuleFor(v => v.SourceImageType)
            .IsInEnum()
            .When(v => v.ImageType == ImageTypeEnum.EnhanceImage)
            .WithMessage("SourceImageType must be a valid enum value when ImageType is Enhance");
        
        RuleFor(v => v.ImageNumberToReplaceWith)
            .GreaterThan(0)
            .WithMessage("ImageNumber must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("ImageNumber must be less than or equal to 100");
    }
}
