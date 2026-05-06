using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Validators;

public class AdminUserCreateValidator : RishviAbstractValidator<AdminUserCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminUserCreateValidator() { }

    public AdminUserCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(v => v.Email)
            .NotEmpty()
            .MaximumLength(250)
            .MustAsync(UniqueEmailAsync)
            .WithMessage("{PropertyName} already used with other resource.");

        RuleFor(v => v.Password)
            .NotEmpty()
            .Length(6, 20);
    }

    private async Task<bool> UniqueEmailAsync(string email, CancellationToken cancellation)
    {
        var result = await _unitOfWork.Context.Set<AdminUser>()
            .AnyAsync(w => w.Email == email, cancellation);
        return !result;
    }

}
