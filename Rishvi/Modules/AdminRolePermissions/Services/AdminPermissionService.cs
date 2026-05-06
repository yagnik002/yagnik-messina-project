using Rishvi.Modules.AdminRolePermissions.CacheManagers;
using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.AdminRolePermissions.Models.DTOs;
using Rishvi.Modules.AdminRolePermissions.Validators;

namespace Rishvi.Modules.AdminRolePermissions.Services;

/// <summary>
/// Admin Permission Service
/// </summary>
public class AdminPermissionService : IAdminPermissionService
{
    private readonly IRepository<AdminPermission> _adminPermissionRepository;
    private readonly AdminPermissionValidator _adminPermissionValidator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private SqlContext _context { get; }

    public AdminPermissionService(
        IRepository<AdminPermission> adminPermissionRepository,
        AdminPermissionValidator adminPermissionValidator,
        IUnitOfWork unitOfWork, IMapper mapper,
        SqlContext context)
    {
        _adminPermissionRepository = adminPermissionRepository;
        _adminPermissionValidator = adminPermissionValidator;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    /// <summary>
    /// Lists the admin permissions.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(AdminPermissionFilterDto dto)
    {
        var data = await _adminPermissionRepository
            .AsNoTracking()
            .OrderBy(o => o.Left)
            .Select(x => new AdminPermissionListDto()
            {
                Id = x.Id,
                Name = x.Name,
                DisplayName = x.DisplayName,
                Depth = _adminPermissionRepository
                    .AsNoTracking()
                    .Count(w => w.Left < x.Left && w.Right > x.Right),
            })
            .ToListAsync();

        var result = data.Select(ss => new AdminPermissionListDto()
        {
            Id = ss.Id,
            Name = ss.Name,
            DisplayName = ss.Depth == 0 ? ss.DisplayName : " | - ".Repeat(ss.Depth) + ss.DisplayName,
            Depth = ss.Depth,
        }).ToList();

        return await new Result()
            .SetDataAsync(result);
    }

    /// <summary>
    /// Deletes the admin permissions.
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

        var query = _adminPermissionRepository
            .AsNoTracking()
            .Include(i => i.AdminRolesAdminPermissions)
            .Where(q => ids.Contains(q.Id));

        if (query.Any(w => w.AdminRolesAdminPermissions.Any()))
        {
            return new Result()
                .SetError("You can't delete any record(s) which are assigned to any other record(s).");
        }

        foreach (var item in ids)
        {
            var modules = _adminPermissionRepository
                .AsNoTracking()
                .Where(w => w.ParentId == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _adminPermissionRepository.Delete(childItem.Id);
            }

            _adminPermissionRepository.Delete(item);
            _unitOfWork.Commit();

            try
            {
                using (var context = _context)
                {
                    context.BuildTree("AdminPermission");
                }
            }
            catch (Exception)
            {
                
                return await new Result()
                .SetErrorAsync("Failed to rebuild AdminPermission tree after deletion.");
            }
        }

        var result = new Result()
            .SetSuccess(Messages.RecordDelete, await query.CountAsync());

        AdminRoleCacheManager.ClearCache();

        return result;
    }

    /// <summary>
    /// Creates the admin permissions.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(AdminPermissionDto dto)
    {
        var result = await _adminPermissionValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = _mapper.Map<AdminPermission>(dto);

        await _adminPermissionRepository.AddAsync(entity);

        await _unitOfWork.CommitAsync();

        if (dto.ParentId == null)
        {
            var maxNestedSet = _adminPermissionRepository.Get().Max(c => c.Right) ?? 0;
            entity.Left = maxNestedSet + 1;
            entity.Right = maxNestedSet + 2;
            entity.Depth = 0;
        }
        else
        {
            var parentAdminPermission = _adminPermissionRepository.Get().First(w => w.Id == entity.ParentId);

            var valNode = parentAdminPermission.Left + 1 == parentAdminPermission.Right
                ? parentAdminPermission.Left
                : parentAdminPermission.Right - 1;

            var rightNodes = _adminPermissionRepository.Get().Where(f => f.Right > valNode).ToList();
            rightNodes.ForEach(c => c.Right = c.Right + 2);

            var leftNodes = _adminPermissionRepository.Get().Where(f => f.Left > valNode).ToList();
            leftNodes.ForEach(c => c.Left = c.Left + 2);

            entity.Left = valNode + 1;
            entity.Right = valNode + 2;
            entity.Depth = parentAdminPermission.Depth + 1;
        }

        await _adminPermissionRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        AdminPermissionCacheManager.ClearCache();

        result.Id = entity.Id;

        return await result
            .SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Gets the admin permissions by identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
            .SetDataAsync(new AdminPermissionDto());
        }

        var entity = await _adminPermissionRepository
            .GetByIdAsync(id);

        return await new Result()
            .SetDataAsync(_mapper.Map<AdminPermissionDto>(entity));
    }

    /// <summary>
    /// Edits the admin permissions.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(AdminPermissionDto dto)
    {
        var result = await _adminPermissionValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _adminPermissionRepository
            .GetByIdAsync(dto.Id);

        if (entity == null)
        {
            return null;
        }

        _mapper.Map(dto, entity);

        await _adminPermissionRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        try
        {
            using (var context = _context)
            {
                context.BuildTree("AdminPermission");
            }
        }
        catch (Exception )
        {
            return new Result()
                .SetError("Failed to rebuild AdminPermission tree after deletion.");
        }

        AdminPermissionCacheManager.ClearCache();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    /// <summary>
    /// Gets the sequence data.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetSequenceDataAsync()
    {
        var data = await _adminPermissionRepository
            .AsNoTracking()
            .OrderBy(o => o.Left)
            .Select(s => new AdminPermissionDto
            {
                Id = s.Id,
                Name = s.Name,
                DisplayName = s.DisplayName,
                Depth = _adminPermissionRepository
                    .AsNoTracking()
                    .Count(w => w.Left < s.Left && w.Right > s.Right),
                Left = s.Left,
                Right = s.Right,
                ParentId = s.ParentId ?? Guid.Parse("00000000-0000-0000-0000-000000000000")
            }).ToListAsync();

        return await new Result()
            .SetDataAsync(data);
    }

    /// <summary>
    /// Saves the sequence data.
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public async Task SaveSequenceDataAsync(IList<AdminPermissionSequenceDto> data)
    {
        var adminPermissions = await _adminPermissionRepository
            .AsNoTracking()
            .ToListAsync();

        var sequence = 1;

        
        await SetPermissionTreeAsync(adminPermissions, data, null, sequence);

        await _unitOfWork.CommitAsync();

        AdminRoleCacheManager.ClearCache();
    }

    /// <summary>
    /// Set Permission Tree
    /// </summary>
    /// <param name="adminPermissions"></param>
    /// <param name="data"></param>
    /// <param name="parentId"></param>
    /// <param name="sequence"></param>
    /// <returns></returns>
    private async Task<(List<AdminPermission> adminPermissions, int sequence)> SetPermissionTreeAsync(
        List<AdminPermission> adminPermissions,
        IEnumerable<AdminPermissionSequenceDto> data,
        Guid? parentId,
        int sequence)
    {
        foreach (var perms in data)
        {
            var adminPermission = adminPermissions.First(w => w.Id == perms.Item.Id);

            adminPermission.Left = sequence++;
            adminPermission.ParentId = parentId;

            if (perms.Children != null && perms.Children.Any())
            {
                return await SetPermissionTreeAsync(adminPermissions, perms.Children, adminPermission.Id, sequence);
            }

            adminPermission.Right = sequence++;
            await _adminPermissionRepository.UpdateAsync(adminPermission);
        }

        return (adminPermissions, sequence);
    }

    /// <summary>
    /// Gets the admin permissions.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAdminPermissionsAsync()
    {
        var data = await _adminPermissionRepository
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
                ParentId = s.ParentId ?? Guid.Parse("00000000-0000-0000-0000-000000000000")
            }).ToListAsync();

        return await new Result()
            .SetDataAsync(data);
    }
}
