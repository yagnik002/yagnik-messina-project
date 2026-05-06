using Rishvi.Modules.AdminRolePermissions.Models.DTOs;

namespace Rishvi.Modules.AdminRolePermissions.Services;

/// <summary>
/// Admin Permission Service
/// </summary>
public interface IAdminPermissionService
{
    Task<Result> ListAsync(
        AdminPermissionFilterDto dto);
    
    Task<Result> DeleteAsync(
        IList<Guid> ids);
    
    Task<Result> CreateAsync(
        AdminPermissionDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> EditAsync(
        AdminPermissionDto dto);
    
    Task<Result> GetSequenceDataAsync();
    
    Task SaveSequenceDataAsync(
        IList<AdminPermissionSequenceDto> data);
    
    Task<Result> GetAdminPermissionsAsync();
}
