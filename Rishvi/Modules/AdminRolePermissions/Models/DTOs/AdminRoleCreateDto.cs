namespace Rishvi.Modules.AdminRolePermissions.Models.DTOs;

public class AdminRoleCreateDto
{
    public string Name { get; set; }
    public List<Guid> Permissions { get; set; }
}
