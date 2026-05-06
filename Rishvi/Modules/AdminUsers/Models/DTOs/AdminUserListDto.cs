namespace Rishvi.Modules.AdminUsers.Models.DTOs;

public class AdminUserListDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<IdNameDto> Roles { get; set; }
}
