using Rishvi.Modules.AdminUsers.Models.DTOs;

namespace Rishvi.Modules.AdminUsers.Services;

/// <summary>
/// Admin User Service
/// </summary>
public interface IAdminUserService
{
    Task<Result> ListAsync(
        AdminUserFilterDto dto);
    
    Task<Result> ByIdAsync(
        Guid id);
    
    Task<Result> CreateAsync(
        AdminUserCreateDto dto);
    
    Task<Result> EditAsync(
        AdminUserEditDto dto);
    
    Task<Result> ActiveAsync(
        IdsDto dto);
    
    Task<Result> InActiveAsync(
        IdsDto dto);
    
    Task<Result> DeleteAsync(
        IdsDto dto);
    
    Task<Result> GetEditProfileAsync(
        Guid id);
    
    Task<Result> SaveEditProfileAsync(
        AdminEditProfileDto dto);
    
    Task<Result> GetChangePasswordAsync(
        Guid id);
    
    Task<Result> SaveChangePasswordAsync(
        AdminChangePasswordDto dto);
    
    Task<Result> GetAllActiveUsers();
    
    Task<bool> Check_LoggedInUserIsAdministratorOrNotAsync(
        Guid loggedInUserId);
    
    bool Check_LoggedInUserIsAdministratorOrNot(
        Guid loggedInUserId);
    
    Task<Result> GetOtherUser(
        Guid Id);
    
    Task<List<Guid>> GetMappedUsersAsync(
        Guid loggedInUserId);
    
    List<Guid> GetMappedUsers(
        Guid loggedInUserId);
    
    Guid GetRishviAdminUserId();
}
