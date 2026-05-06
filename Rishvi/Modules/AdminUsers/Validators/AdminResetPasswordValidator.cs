using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminResetPasswordValidator : AbstractValidator<AdminResetPasswordDto>
{
    public AdminResetPasswordValidator()
    {
        RuleFor(v => v.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(v => v.Password)
            .NotEmpty()
            .Length(6, 20)
            .Equal(v => v.ConfirmPassword)
            .WithMessage(Messages.BothPasswordMatch);

        RuleFor(v => v.ConfirmPassword)
            .NotEmpty()
            .Length(6, 20);
    }
}
