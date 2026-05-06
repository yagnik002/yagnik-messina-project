using Rishvi.Modules.AdminRolePermissions.CacheManagers;
using Rishvi.Modules.AdminRolePermissions.Filters;
using Rishvi.Modules.AdminRolePermissions.ListOrders;
using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Validators;

namespace Rishvi.Modules.AdminRolePermissions.Services;

/// <summary>
/// Admin Role Service
/// </summary>
public class AdminRoleService : IAdminRoleService
{
    private readonly IMapper _mapper;
    private readonly IRepository<AdminRole> _adminRoleRepository;
    private readonly AdminRoleCreateValidator _adminRoleCreateValidator;
    private readonly AdminRoleEditValidator _adminRoleEditValidator;
    private readonly IRepository<AdminPermission> _adminPermissionRepository;
    private readonly IRepository<AdminRolesAdminPermissions> _adminRolesAdminPermissionsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AdminRoleService(
        IMapper mapper,
        IRepository<AdminRole> adminRoleRepository,
        AdminRoleCreateValidator adminRoleCreateValidator,
        AdminRoleEditValidator adminRoleEditValidator,
        IRepository<AdminPermission> adminPermissionRepository,
        IRepository<AdminRolesAdminPermissions> adminRolesAdminPermissionsRepository,
        IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _adminRoleRepository = adminRoleRepository;
        _adminRoleCreateValidator = adminRoleCreateValidator;
        _adminRoleEditValidator = adminRoleEditValidator;
        _adminPermissionRepository = adminPermissionRepository;
        _adminRolesAdminPermissionsRepository = adminRolesAdminPermissionsRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Lists the admin roles.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(AdminRoleFilterDto dto)
    {
        var filter = dto ?? new AdminRoleFilterDto();

        var query = _adminRoleRepository
            .AsNoTracking()
            .Include(i => i.AdminRolesAdminPermissionses)
            .ThenInclude(i => i.AdminPermission)
            .Select(t => new AdminRole
            {
                Id = t.Id,
                Name = t.Name,
                SystemName = t.SystemName,
                AdminRolesAdminPermissionses = t.AdminRolesAdminPermissionses
            });

        query = new AdminRoleFilter(query, filter).FilteredQuery();
        query = new AdminRoleListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            
            .Select(s => new AdminRoleListDto()
            {
                Id = s.Id,
                Name = s.Name,
                SystemName = s.SystemName,
                Permissions = s.AdminRolesAdminPermissionses
                    .Select(t => new IdNameDto() { Id = t.AdminPermission.Id, Name = t.AdminPermission.Name })
                    .ToList()
            });

        return await Task.FromResult(result);
    }


    /// <summary>
    /// Get Admin Role by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new AdminRoleEditDto());
        }

        var entity = await _adminRoleRepository
            .AsNoTracking()
            .Include(i => i.AdminRolesAdminPermissionses)
            .ThenInclude(i => i.AdminPermission)
            .Where(w => w.Id == id)
            .Select(t => new AdminRoleEditDto()
            {
                Id = t.Id,
                Name = t.Name,
                PermissionIds = t.AdminRolesAdminPermissionses
                    .Select(s => s.AdminPermission.Id)
                    .ToList()
            }).FirstOrDefaultAsync();

        if (entity != null)
        {
            entity.AllPermissions = await _adminPermissionRepository
            .AsNoTracking()
            .OrderBy(o => o.Left)
            .Select(s => new AdminPermissionDropDownDto
            {
                Id = s.Id,
                Name = s.Name,
                DisplayName = s.DisplayName,
                Depth = _adminPermissionRepository
                    .AsNoTracking()
                    .Count(w => w.Left < s.Left && w.Right > s.Right),
                Left = s.Left,
                Right = s.Right,
                ParentId = s.ParentId
            }).ToListAsync();
        }

        return await new Result().SetDataAsync(entity);
    }

    /// <summary>
    /// Create Admin Role
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(AdminRoleCreateDto dto)
    {
        var result = await _adminRoleCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = _mapper.Map<AdminRole>(dto);
        entity.SystemName = await GenerateUniqueSlugAsync(entity.Name, slugFieldName: "SystemName");
        entity.AdminRolesAdminPermissionses = new List<AdminRolesAdminPermissions>();
        await _adminRoleRepository.AddAsync(entity);

        foreach (var roleId in dto.Permissions)
        {
            entity.AdminRolesAdminPermissionses.Add(new AdminRolesAdminPermissions()
            {
                AdminPermission = await _adminPermissionRepository.GetByIdAsync(roleId)
            });
        }

        await _unitOfWork.CommitAsync();
        AdminRoleCacheManager.ClearCache();

        result.Id = entity.Id;
        return await result.SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Generate Unique Slug
    /// </summary>
    /// <param name="phrase"></param>
    /// <param name="id"></param>
    /// <param name="slugFieldName"></param>
    /// <returns></returns>
    public async Task<string> GenerateUniqueSlugAsync(
        string phrase,
        Guid? id = null,
        string slugFieldName = "Slug")
    {
        int? loop = null;
        var slug = phrase.GenerateSlug();

        var query = _adminRoleRepository
            .AsNoTracking()
            .Where(x => x.SystemName == slug)
            .AsQueryable();

        if (id != null)
        {
            query = query.Where(x => x.Id != id).AsQueryable();
        }

        while (await query.AnyAsync())
        {
            loop = loop == null ? 1 : loop + 1;
            slug = phrase.GenerateSlug() + "-" + loop;
        }

        return slug;
    }

    /// <summary>
    /// Delete Admin Roles
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IList<Guid> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return new Result()
                .SetError(Messages.SelectAtLeastOneItemFromList);
        }

        var query = _adminRoleRepository
            .AsNoTracking()
            .Include(i => i.AdminUsersAdminRoles)
            .Where(q => ids.Contains(q.Id));

        if (query.Any(w => w.AdminUsersAdminRoles.Any()))
        {
            return new Result()
                .SetError("You can't delete any record(s) which are assigned to any other record(s).");
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, query.Count());

        await _adminRolesAdminPermissionsRepository
            .AsNoTracking()
            .Where(w => ids.Contains(w.AdminRoleId))
            .DeleteAsync();

        await query.DeleteAsync();
        AdminRoleCacheManager.ClearCache();

        return result;
    }

    /// <summary>
    /// Edit Admin Role
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(AdminRoleEditDto dto)
    {
        var result = await _adminRoleEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _adminRoleRepository
            .AsNoTracking()
            .Include(i => i.AdminRolesAdminPermissionses)
            .FirstOrDefaultAsync(s => s.Id == dto.Id);

        if (entity == null)
        {
            return null;
        }

        _mapper.Map(dto, entity);
        await _adminRoleRepository.UpdateAsync(entity);
        await ChildPermissionUpdateAsync(entity, dto);

        await _unitOfWork.CommitAsync();
        AdminRoleCacheManager.ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Child Permission Update
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    private async Task ChildPermissionUpdateAsync(AdminRole entity, AdminRoleEditDto dto)
    {
        var currentRecords = entity.AdminRolesAdminPermissionses
            .Select(s => s.AdminPermissionId)
            .ToList();

        var addedRecords = dto.PermissionIds.Except(currentRecords).ToList();

        foreach (var record in addedRecords)
        {
            entity.AdminRolesAdminPermissionses.Add(
                new AdminRolesAdminPermissions()
                {
                    AdminPermission = await _adminPermissionRepository.GetByIdAsync(record)
                });
        }

        var deletedRecords = currentRecords.Except(dto.PermissionIds).ToList();

        foreach (var record in deletedRecords)
        {
            entity.AdminRolesAdminPermissionses
                .Remove(entity.AdminRolesAdminPermissionses
                .First(w => w.AdminPermissionId == record));
        }
    }

    /// <summary>
    /// Get Roles
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetRolesAsync()
    {
        var data = await _adminRoleRepository
            .AsNoTracking()
            .Select(t => new IdNameDto
            {
                Id = t.Id,
                Name = t.Name,
            }).ToListAsync();

        return await new Result().SetDataAsync(data);
    }
}
