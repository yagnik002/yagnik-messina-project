using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Services;

/// <summary>
/// Admin Role Service
/// </summary
public interface IAdminRoleService
{
    Task<Result> ListAsync(
        AdminRoleFilterDto dto);
    
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        AdminRoleCreateDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        AdminRoleEditDto dto);
    
    Task<Result> GetRolesAsync();
}
