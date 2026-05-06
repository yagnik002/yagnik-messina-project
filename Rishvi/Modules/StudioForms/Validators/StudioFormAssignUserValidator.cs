using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Validators;

public class StudioFormAssignUserValidator : RishviAbstractValidator<StudioFormAssignUserDto>
{
    public StudioFormAssignUserValidator()
    {
        RuleFor(v => v.StudioId)
            .NotEmpty();

        RuleFor(v => v.AssignedUserId)
            .NotEmpty();

        RuleFor(v => v.StudioCreateDate)
            .NotEmpty();
    }
}
