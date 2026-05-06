using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Validators;

public class DatabaseFormNotWorkingImageValidator : RishviAbstractValidator<DatabaseFormNotWorkingImageDto>
{
    public DatabaseFormNotWorkingImageValidator()
    {
        RuleFor(v => v.EditedImageLink)
            .NotEmpty()
            .NotNull()
            .WithMessage("ImageLink should not be blank");
    }
}
