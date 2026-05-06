using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminUserEditValidator : RishviAbstractValidator<AdminUserEditDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminUserEditValidator() { }

    public AdminUserEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(100);

        RuleFor(v => v)
            .MustAsync(UniqueEmailAsync)
            .WithMessage("{PropertyName} already used with other user.");

        WhenAsync(CheckPasswordAsync, () =>
        {
            RuleFor(v => v.NewPassword).NotEmpty().Length(6, 20);
        });
    }

    private async Task<bool> CheckPasswordAsync(AdminUserEditDto dto, CancellationToken arg2)
    {
        return await Task.FromResult(!string.IsNullOrEmpty(dto.NewPassword));
    }

    private async Task<bool> UniqueEmailAsync(AdminUserEditDto dto, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<AdminUser>()
            .AnyAsync(w => w.Email == dto.Email && w.Id != dto.Id, cancellation);
        return !result;
    }

}
