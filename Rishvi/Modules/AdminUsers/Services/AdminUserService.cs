using System;
using AutoMapper.QueryableExtensions;

using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminUsers.CacheManagers;
using Rishvi.Modules.AdminUsers.Filters;
using Rishvi.Modules.AdminUsers.ListOrders;
using Rishvi.Modules.AdminUsers.Models.DTOs;
using Rishvi.Modules.AdminUsers.Validators;
using Rishvi.Modules.Core.Encryption;

namespace Rishvi.Modules.AdminUsers.Services;

/// <summary>
/// Admin User Service
/// </summary>
public class AdminUserService : IAdminUserService
{
    private readonly IMapper _mapper;
    private readonly IRepository<AdminUser> _adminUserRepository;
    private readonly IRepository<AdminUserMappings> _adminUserMappingsRepository;
    private readonly IRepository<AdminUsersAdminRoles> _adminUsersAdminRolesRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<AdminRole> _adminRoleRepository;
    private readonly AdminUserCreateValidator _adminUserCreateValidator;
    private readonly AdminUserEditValidator _adminUserEditValidator;
    private readonly AdminEditProfileValidator _adminEditProfileValidator;
    private readonly AdminChangePasswordValidator _adminChangePasswordValidator;
    private readonly AdminUserActiveValidator _adminUserActiveValidator;
    private readonly AdminUserDeleteValidator _adminUserDeleteValidator;
    private readonly IRepository<AdminRolesAdminPermissions> _adminRolesAdminPermissionsRepository;

    public AdminUserService(
        IRepository<AdminUser> adminUserRepository,
        IRepository<AdminUserMappings> adminUserMappingsRepository,
        IRepository<AdminRole> adminRoleRepository,
        IRepository<AdminUsersAdminRoles> adminUsersAdminRolesRepository,
        IRepository<AdminRolesAdminPermissions> adminRolesAdminPermissionsRepository,
        IMapper mapper,
        IUnitOfWork unitOfWork,
        AdminUserCreateValidator adminUserCreateValidator,
        AdminUserEditValidator adminUserEditValidator,
        AdminEditProfileValidator adminEditProfileValidator,
        AdminChangePasswordValidator adminChangePasswordValidator,
        AdminUserActiveValidator adminUserActiveValidator,
        AdminUserDeleteValidator adminUserDeleteValidator)
    {
        _adminUserRepository = adminUserRepository;
        _adminRoleRepository = adminRoleRepository;
        _adminUserMappingsRepository = adminUserMappingsRepository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _adminUsersAdminRolesRepository = adminUsersAdminRolesRepository;
        _adminRolesAdminPermissionsRepository = adminRolesAdminPermissionsRepository;
        _adminUserCreateValidator = adminUserCreateValidator;
        _adminUserEditValidator = adminUserEditValidator;
        _adminEditProfileValidator = adminEditProfileValidator;
        _adminChangePasswordValidator = adminChangePasswordValidator;
        _adminUserActiveValidator = adminUserActiveValidator;
        _adminUserDeleteValidator = adminUserDeleteValidator;
    }

    /// <summary>
    /// Lists the admin users.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(AdminUserFilterDto dto)
    {
        var filter = dto ?? new AdminUserFilterDto();

        var query = _adminUserRepository
            .AsNoTracking()
            .Include(i => i.AdminUsersAdminRoles)
            .ThenInclude(i => i.AdminRole)
            .Select(t => new AdminUser
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                LastLoginAt = t.LastLoginAt,
                IsActive = t.IsActive,
                AdminUsersAdminRoles = t.AdminUsersAdminRoles
            });

        query = new AdminUserFilter(query, filter).FilteredQuery();
        query = new AdminUserListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)            
            .Select(s => new AdminUserListDto()
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                LastLoginAt = s.LastLoginAt,
                IsActive = s.IsActive,
                Roles = s.AdminUsersAdminRoles
                    .Select(t => new IdNameDto() { Id = t.AdminRole.Id, Name = t.AdminRole.Name })
                    .ToList()
            });

        return await Task.FromResult(result);
    }


    /// <summary>
    /// Get admin user by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var adminUserEditDto = new AdminUserEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(adminUserEditDto);
        }

        var entity = await _adminUserRepository
            .AsNoTracking()
            .Include(i => i.AdminUserMappings)
            .Include(i => i.AdminUsersAdminRoles)
            .ThenInclude(i => i.AdminRole)
            .FirstOrDefaultAsync(s => s.Id == id);

        adminUserEditDto = _mapper.Map<AdminUserEditDto>(entity);

        return await new Result()
            .SetDataAsync(adminUserEditDto);
    }

    /// <summary>
    /// Create admin user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(AdminUserCreateDto dto)
    {
        var result = await _adminUserCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var administratorRoleUser = _adminUserRepository
            .AsNoTracking()
            .Include(i => i.AdminUsersAdminRoles)
            .ThenInclude(i => i.AdminRole)
            .Where(w => w.AdminUsersAdminRoles.Any(a => a.AdminRole.Name == "Administrator"))
            .Select(s => s.Id)
            .ToList();


        var entity = _mapper.Map<AdminUser>(dto);
        await _adminUserRepository.AddAsync(entity);

        foreach (var roleId in dto.Roles)
        {
            entity.AdminUsersAdminRoles.Add(new AdminUsersAdminRoles
            {
                AdminRole = await _adminRoleRepository.GetByIdAsync(roleId)
            });
        }

        await _unitOfWork.CommitAsync();

        foreach (var userId in dto.Users)
        {
            var data = new AdminUserMappings()
            {
                ParentUserId = entity.Id,
                UserId = userId
            };
            await _adminUserMappingsRepository.AddAsync(data);
        }

        // add automaticaly in administrator role's user
        foreach (var item in administratorRoleUser)
        {
            var data = new AdminUserMappings()
            {
                ParentUserId = item,
                UserId = entity.Id
            };
            await _adminUserMappingsRepository.AddAsync(data);

        }

        await _unitOfWork.CommitAsync();
        ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Edit admin user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(AdminUserEditDto dto)
    {
        dto ??= new AdminUserEditDto();

        var result = await _adminUserEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _adminUserRepository
            .AsNoTracking()
            .Include("AdminUsersAdminRoles")
            .FirstAsync(s => s.Id == dto.Id);

        entity.AccountLockedOn = null;
        entity.WrongPasswordAttempt = 0;

        _mapper.Map(dto, entity);

        await _adminUserRepository.UpdateAsync(entity);
        await ChildRoleUpdateAsync(entity, dto);


        var deletedRecords = await _adminUserMappingsRepository
            .AsNoTracking()
            .Where(w => w.ParentUserId == dto.Id)
            .Select(s => s.Id)
            .ToListAsync();

        foreach (var item in deletedRecords)
        {
            await _adminUserMappingsRepository.DeleteAsync(item);
        }

        foreach (var item in dto.Users)
        {
            var data = new AdminUserMappings()
            {
                ParentUserId = dto.Id,
                UserId = item
            };
            await _adminUserMappingsRepository.AddAsync(data);
        }

        await _unitOfWork.CommitAsync();
        ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Child role update
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    private async Task ChildRoleUpdateAsync(AdminUser entity, AdminUserEditDto dto)
    {
        var currentRecords = entity.AdminUsersAdminRoles
            .Select(s => s.AdminRoleId)
            .ToList();

        var addedRecords = dto.Roles.Except(currentRecords).ToList();

        foreach (var record in addedRecords)
        {
            entity.AdminUsersAdminRoles.Add(
                new AdminUsersAdminRoles()
                {
                    AdminRole = await _adminRoleRepository.GetByIdAsync(record)
                });
        }

        var deletedRecords = currentRecords.Except(dto.Roles).ToList();

        foreach (var record in deletedRecords)
        {
            entity.AdminUsersAdminRoles
                .Remove(entity.AdminUsersAdminRoles.First(w => w.AdminRoleId == record));
        }
    }

    /// <summary>
    /// Active admin user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ActiveAsync(IdsDto dto)
    {
        var result = await _adminUserActiveValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
        {
            return result;
        }

        var query = _adminUserRepository
            .AsNoTracking()
            .Where(q => dto.Ids.Contains(q.Id));

        foreach (var entity in query)
        {
            entity.IsActive = true;
            await _adminUserRepository.UpdateAsync(entity);
        }

        await _unitOfWork.CommitAsync();
        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordActivate, await query.CountAsync());
    }

    /// <summary>
    /// InActive admin user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> InActiveAsync(IdsDto dto)
    {
        var result = await _adminUserActiveValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
        {
            return result;
        }

        var query = _adminUserRepository
            .AsNoTracking()
            .Where(q => dto.Ids.Contains(q.Id));

        foreach (var entity in query)
        {
            entity.IsActive = false;
            await _adminUserRepository.UpdateAsync(entity);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordActivate, await query.CountAsync());
    }

    /// <summary>
    /// Delete admin user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        if (dto == null || dto.Ids.Count == 0)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var result = await _adminUserDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
        {
            return result;
        }

        foreach (var id in dto.Ids)
        {
            await _adminUserRepository.DeleteAsync(id);

            var deletedUserRecords = await _adminUserMappingsRepository
                .AsNoTracking()
                .Where(w => w.UserId == id).Select(s => s.Id)
                .ToListAsync();

            foreach (var item in deletedUserRecords)
            {
                await _adminUserMappingsRepository.DeleteAsync(item);
            }

            var deletedRecords = await _adminUserMappingsRepository
                .AsNoTracking()
                .Where(w => w.ParentUserId == id)
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var item in deletedRecords)
            {
                await _adminUserMappingsRepository.DeleteAsync(item);
            }
        }

        try
        {
            await _unitOfWork.CommitAsync();
            ClearCache();
        }
        catch
        {
            return await new Result()
                .SetErrorAsync(Messages.UserInUse);
        }

        return await new Result()
            .SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Get edit profile
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetEditProfileAsync(Guid id)
    {
        var profile = await _adminUserRepository
            .AsNoTracking()
            .Where(w => w.Id == id)
            .ProjectTo<AdminEditProfileDto>(new MapperConfiguration(mcg => mcg.CreateMap<AdminUser, AdminEditProfileDto>()))
            .FirstOrDefaultAsync();

        return await new Result().SetDataAsync(profile);
    }

    /// <summary>
    /// Save edit profile
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> SaveEditProfileAsync(AdminEditProfileDto dto)
    {
        dto ??= new AdminEditProfileDto();

        var result = await _adminEditProfileValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _adminUserRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);

        await _adminUserRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Get change password
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> GetChangePasswordAsync(Guid id)
    {
        return await new Result().SetDataAsync(new AdminChangePasswordDto()
        {
            Id = id
        });
    }

    /// <summary>
    /// Save change password
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> SaveChangePasswordAsync(AdminChangePasswordDto dto)
    {
        dto ??= new AdminChangePasswordDto();

        var result = await _adminChangePasswordValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _adminUserRepository.GetByIdAsync(dto.Id);

        var salt = SecurityHelper.GenerateSalt();

        entity.Salt = salt;
        entity.Password = SecurityHelper.GenerateHash(dto.NewPassword, salt);

        await _adminUserRepository.UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        AdminUsersCacheManager.ClearCache();
    }

    /// <summary>
    /// Get permissions
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<Result> GetPermissionsAsync(Guid userId)
    {
        var roleIds = await _adminUsersAdminRolesRepository
            .AsNoTracking()
            .Where(w => w.AdminUserId == userId)
            .Select(s => s.AdminRoleId)
            .ToListAsync();

        var permissions = await _adminRolesAdminPermissionsRepository
            .AsNoTracking()
            .Include(i => i.AdminPermission)
            .Where(w => roleIds.Contains(w.AdminRoleId))
            .OrderBy(o => o.AdminPermission.Left)
            .Select(s => s.AdminPermission.Name)
            .ToListAsync();

        return await new Result().SetDataAsync(permissions);
    }

    /// <summary>
    /// Get all active users
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllActiveUsers()
    {

        var results = _adminUserRepository
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(s => new ActiveUserDropdownDto()
            {
                Id = s.Id,
                Name = s.Name,
                IsActive = s.IsActive
            }).ToList();

        return await new Result().SetDataAsync(results);
    }

    /// <summary>
    /// Get other user
    /// </summary>
    /// <param name="Id"></param>
    /// <returns></returns>
    public async Task<Result> GetOtherUser(Guid Id)
    {
        var results = _adminUserRepository.AsNoTracking()
            .Where(w => w.Id != Id)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();

        return await new Result().SetDataAsync(results);
    }

    /// <summary>
    /// Check LoggedIn User Is Administrator Or Not
    /// </summary>
    /// <param name="loggedInUserId"></param>
    /// <returns></returns>
    public async Task<bool> Check_LoggedInUserIsAdministratorOrNotAsync(Guid loggedInUserId)
    {

        var user = _adminUsersAdminRolesRepository
            .AsNoTracking()
            .Include(i => i.AdminRole)
            .Where(w => w.AdminUserId == loggedInUserId && w.AdminRole.SystemName == "administrator")
            .ToList();

        if (user.Count > 0)
            return await Task.FromResult(true);
        else
            return await Task.FromResult(false);
    }

    /// <summary>
    /// Check LoggedIn User Is Administrator Or Not
    /// </summary>
    /// <param name="loggedInUserId"></param>
    /// <returns></returns>
    public bool Check_LoggedInUserIsAdministratorOrNot(Guid loggedInUserId)
    {
        var user = _adminUsersAdminRolesRepository
            .AsNoTracking()
            .Include(i => i.AdminRole)
            .Where(w => w.AdminUserId == loggedInUserId && w.AdminRole.SystemName == "administrator")
            .ToList();

        if (user.Count > 0)
            return true;
        else
            return false;
    }

    /// <summary>
    /// Get Mapped Users
    /// </summary>
    /// <param name="loggedInUserId"></param>
    /// <returns></returns>
    public async Task<List<Guid>> GetMappedUsersAsync(Guid loggedInUserId)
    {
        List<Guid> userIds = await _adminUserMappingsRepository
            .AsNoTracking()
            .Where(w => w.ParentUserId == loggedInUserId)
            .Select(s => s.UserId).ToListAsync();

        if (userIds == null)
            userIds = new List<Guid>() { loggedInUserId };
        else
            userIds.Add(loggedInUserId);

        return await Task.FromResult(userIds);
    }

    /// <summary>
    /// Get Mapped Users
    /// </summary>
    /// <param name="loggedInUserId"></param>
    /// <returns></returns>
    public List<Guid> GetMappedUsers(Guid loggedInUserId)
    {
        List<Guid> userIds = _adminUserMappingsRepository
            .AsNoTracking()
            .Where(w => w.ParentUserId == loggedInUserId)
            .Select(s => s.UserId)
            .ToList();

        if (userIds == null)
            userIds = new List<Guid>() { loggedInUserId };
        else
            userIds.Add(loggedInUserId);

        return userIds;
    }

    /// <summary>
    /// Get Rishvi Admin User Id
    /// </summary>
    /// <returns></returns>
    public Guid GetRishviAdminUserId()
    {
        var user = _adminUserRepository
            .AsNoTracking()
            .FirstOrDefault(w => w.Email == "admin@rishvi.co.uk");

        return user?.Id ?? Guid.Empty;
    }
}
