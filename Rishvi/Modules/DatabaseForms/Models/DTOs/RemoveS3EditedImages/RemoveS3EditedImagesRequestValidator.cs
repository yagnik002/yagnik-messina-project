namespace Rishvi.Modules.DatabaseForms.Models.DTOs.RemoveS3EditedImages;

/// <summary>
/// Validator for RemoveS3EditedImagesRequest.
/// </summary>
public class RemoveS3EditedImagesRequestValidator : RishviAbstractValidator<RemoveS3EditedImagesRequest>
{
    public RemoveS3EditedImagesRequestValidator()
    {
        RuleFor(x => x.StudioId)
            .NotEmpty()
            .WithMessage("StudioId is required.");

        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("UserId is required.");

        RuleFor(x => x.CreatedAt)
            .NotEmpty()
            .WithMessage("CreatedAt is required.");
    }
}
