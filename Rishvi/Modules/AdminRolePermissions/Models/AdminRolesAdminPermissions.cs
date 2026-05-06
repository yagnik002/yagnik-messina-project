namespace Rishvi.Modules.AdminRolePermissions.Models;

public class AdminRolesAdminPermissions
{
    public Guid AdminRoleId { get; set; }
    public AdminRole AdminRole { get; set; }

    public Guid AdminPermissionId { get; set; }
    public AdminPermission AdminPermission { get; set; }

    /// <summary>
    /// Creates a new instance of the <see cref="AdminRolesAdminPermissions"/> class.
    /// </summary>
    /// <param name="adminRole"></param>
    /// <param name="adminPermission"></param>
    /// <returns></returns>
    public static AdminRolesAdminPermissions Create(
        AdminRole adminRole, 
        AdminPermission adminPermission)
    {
        return new AdminRolesAdminPermissions
        {
            AdminRoleId = adminRole.Id,
            AdminPermissionId = adminPermission.Id
        };
    }

    /// <summary>
    /// Creates a new instance of the <see cref="AdminRolesAdminPermissions"/> class.
    /// </summary>
    /// <param name="adminRole"></param>
    /// <param name="adminPermissionId"></param>
    /// <returns></returns>
    public static AdminRolesAdminPermissions Create(
        AdminRole adminRole, 
        Guid adminPermissionId)
    {
        return new AdminRolesAdminPermissions
        {
            AdminRoleId = adminRole.Id,
            AdminPermissionId = adminPermissionId
        };
    }
}
