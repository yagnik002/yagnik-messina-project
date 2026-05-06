using Rishvi.Modules.Users.Models.DTOs;

namespace Rishvi.Modules.Users.Validators;

public class UserAdminEmailValidator : RishviAbstractValidator<UserAdminEmailDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public UserAdminEmailValidator() { }

    public UserAdminEmailValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.EmailAddress)
            .EmailAddress()
            .NotEmpty()
            .MaximumLength(250)
            .MustAsync(CheckEmailAddressAsync)
            .WithMessage("Invalid Email Address");
    }

    private async Task<bool> CheckEmailAddressAsync(string emailAddress, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<Models.User>()
            .AnyAsync(w => w.EmailAddress == emailAddress,cancellation);

        return result;
    }
}
