using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Validators;

/// <summary>
/// Validator for AdminRoleCreateDto
/// </summary>
public class AdminRoleCreateValidator : AbstractValidator<AdminRoleCreateDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminRoleCreateValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(v => v.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(v => v.Permissions)
            .NotNull()
            .MustAsync(ValidPermissionsAsync)
            .WithMessage("Invalid permission selected.");
    }

    private async Task<bool> ValidPermissionsAsync(List<Guid> permissionIds, CancellationToken cancellation)
    {        
        var countOfPermissions = await _unitOfWork.Context.Set<AdminPermission>()
        .CountAsync(w => permissionIds.Contains(w.Id), cancellation);

        return countOfPermissions == permissionIds.Count;

    }
}
