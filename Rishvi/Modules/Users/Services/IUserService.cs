namespace Rishvi.Modules.Users.Services;

/// <summary>
/// Service for handling user related operations
/// </summary>
public interface IUserService
{
    InstallResponse InstallAppUser(string token);
}
