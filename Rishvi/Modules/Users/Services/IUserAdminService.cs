using Rishvi.Modules.Users.Models.DTOs;

namespace Rishvi.Modules.Users.Services;

/// <summary>
/// Service for handling User Admin operations
/// </summary>
public interface IUserAdminService
{
    Task<Result> ListAsync(
        UserAdminFilterDto dto);

    Task<Result> ByIdAsync(
        Guid id);

    Task<Result> CreateAsync(
        UserAdminCreateDto dto);

    Task<Result> EditAsync(
        UserAdminEditDto dto);

    Task<Result> ActiveAsync(
        IdsDto dto);

    Task<Result> InActiveAsync(
        IdsDto dto);

    Task<Result> DeleteAsync(
        IdsDto dto);

    Task<Result> GetKlaviyoEmailAndTokenByEmailIdAsync(
        string emailAddress);

    Task<Result> UpdateKlaviyoEmailAndTokenByEmailIdAsync(
        UserAdminEmailDto dto);
}
