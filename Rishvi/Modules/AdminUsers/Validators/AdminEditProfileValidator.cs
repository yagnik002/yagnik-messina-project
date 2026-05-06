using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminEditProfileValidator : RishviAbstractValidator<AdminEditProfileDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminEditProfileValidator() { }

    public AdminEditProfileValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(v => v.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(v => v)
            .MustAsync(UniqueEmailAsync)
            .WithMessage("{PropertyName} already used with other user.");
    }

    private async Task<bool> UniqueEmailAsync(AdminEditProfileDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<AdminUser>()
            .AnyAsync(w => w.Email == dto.Email && w.Id != dto.Id, cancellation);
        return !result;
    }


}
