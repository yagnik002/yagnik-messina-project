namespace Rishvi.Modules.AdminUsers.Models;

public class AdminUserMappings
{
    public Guid Id { get; set; }
    public Guid ParentUserId { get; set; }
    public AdminUser ParentUser { get; set; }

    public Guid UserId { get; set; }
    
}
