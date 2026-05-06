using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Validators;

/// <summary>
/// Validator for AdminRoleCreateDto
/// </summary>
public class AdminRoleEditValidator : AbstractValidator<AdminRoleEditDto>
{
    private readonly IUnitOfWork _unitOfWork;
    public AdminRoleEditValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.PermissionIds)
            .NotNull()
            .MustAsync(ValidPermissionsAsync)
            .WithMessage("Invalid permission selected.");
    }

    private async Task<bool> ValidPermissionsAsync(List<Guid> permissionIds, CancellationToken cancellation)
    {
        return await _unitOfWork.Context.Set<AdminPermission>()
            .CountAsync(w =>
                permissionIds.Contains(w.Id), cancellation) == permissionIds.Count;
    }

}
