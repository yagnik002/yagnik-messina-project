using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminForgotPasswordValidator : AbstractValidator<AdminForgotPasswordDto>
{
    public AdminForgotPasswordValidator()
    {
        RuleFor(v => v.Email)
            .NotEmpty()
            .EmailAddress();
    }
}
