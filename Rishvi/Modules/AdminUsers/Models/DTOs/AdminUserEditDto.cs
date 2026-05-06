namespace Rishvi.Modules.AdminUsers.Models.DTOs;

public class AdminUserEditDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string NewPassword { get; set; }
    public bool IsActive { get; set; }
    public List<Guid> Roles { get; set; }
    public List<Guid> Users { get; set; }
}
