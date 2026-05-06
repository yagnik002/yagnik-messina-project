namespace Rishvi.Modules.AdminRolePermissions.Models.DTOs;

public class AdminRoleListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string SystemName { get; set; }
    public List<IdNameDto> Permissions { get; set; }
}
