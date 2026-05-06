using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminLoginValidator : AbstractValidator<AdminLoginDto>
{
    public AdminLoginValidator()
    {
        RuleFor(v => v.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(v => v.Password)
            .NotEmpty();
    }
}
