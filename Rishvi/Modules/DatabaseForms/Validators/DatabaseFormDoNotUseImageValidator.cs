using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Validators;

public class DatabaseFormDoNotUseImageValidator : RishviAbstractValidator<DatabaseFormDoNotUseImageDto>
{

    public DatabaseFormDoNotUseImageValidator()
    {

        RuleFor(v => v.DatabaseFormId)
            .NotEmpty()
            .NotNull()
            .WithMessage("'DatabaseForm Id' must not be empty.");
    }
}
