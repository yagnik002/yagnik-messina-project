using Rishvi.Modules.Tasks.Models.DTO;
using Version = Rishvi.Modules.Tasks.Models.Version;
using Rishvi.Modules.ErrorLogs.Models;
using System.Data.Common;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.Tasks.Models.DTOs;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tasks.Filters;
using Rishvi.Modules.Tasks.ListOrders;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tasks.Services;


/// <summary>
/// Service responsible for managing Version.
/// </summary>
public class VersionService : IVersionService
{
    private readonly IRepository<Version> _versionRepository;
    private readonly IUnitOfWork _unitOfWork;
    public readonly ISystemLogService _systemLogService;
    private readonly IAdminUserService _adminUserService;

    private SqlContext _context { get; }


    public VersionService(
       IRepository<Version> versionRepository,
       SqlContext context,
       IUnitOfWork unitOfWork,
       ISystemLogService systemLogService,
       IAdminUserService adminUserService)
    {
        _systemLogService = systemLogService;
        _versionRepository = versionRepository;
        _context = context;
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
    }

    /// <summary>
    /// Delete Version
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


        int deleteCount = 0;

        foreach (var item in ids)
        {
            var modules = _versionRepository
                .AsNoTracking()
                .Where(w => w.Id == item)
                .ToList();

            foreach (var childItem in modules)
            {
                _versionRepository.Delete(childItem.Id);
            }
            _versionRepository.Delete(item);
            deleteCount += 1;

            _unitOfWork.Commit();
        }

        var result = await new Result()
            .SetSuccessAsync(Messages.RecordDelete, deleteCount);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create Version
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(Version dto, IHeaderDictionary header)
    {
        dto.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        dto.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _versionRepository.AddAsync(dto);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Version by Id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(new Version());
        }

        var entity = await _versionRepository.GetByIdAsync(id);
        return await new Result().SetDataAsync(entity);
    }

    /// <summary>
    /// Edit Version
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(Version entity, IHeaderDictionary header)
    {
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);
        entity.UpdatedById = DeserializeToken.GetLoggedInUserId(header);

        await _versionRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        var result = new Result();

        await result.SetIdAsync(entity.Id);
        return result.SetSuccess(Messages.RecordSaved);
    }

    /// <summary>
    /// Get Versions
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetVersionsAsync(VersionFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new VersionFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _versionRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId);

        query = new VersionFilter(query, filter).FilteredQuery();
        query = new VersionListOrder(query, filter).OrderByQuery();

        var data = query.Select(s => new VersionDto()
        {
            Id = s.Id,
            VersionNumber = s.VersionNumber,
            IsActive = s.IsActive,
            IsDelete = s.IsDelete,
            IsStaging = s.IsStaging,
            IsProduction = s.IsProduction,
            IsCurrentVersion = s.IsCurrentVersion,
            IsLatestVersion = s.IsLatestVersion,
            CreatedAt = s.CreatedAt,
            CreatedById = s.CreatedById,
            UpdatedAt = s.UpdatedAt,
            UpdatedById = s.UpdatedById,
            CreatedBy = s.CreatedBy.Name
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Edit delete for Version
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deleteId"></param>
    /// <returns></returns>
    public async Task<Result> EditDeleteAsync(Guid id, Guid deleteId)
    {
        try
        {
            if (id == Guid.Empty || deleteId == Guid.Empty)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            DbCommand cmd = _context
                .LoadStoredProc("sp_EditDeleteForVersion")
                .WithSqlParam("@id", id)
                .WithSqlParam("@deleteId", deleteId);

            DbHelper.ExecuteStoredProc<dynamic>(cmd);
        }
        catch (Exception ex)
        {
            var systemErrorLog = new SystemLog()
            {
                ModuleName = "VersionEditDeleteAsync",
                RequestHeader = "",
                RequestJson = "",
                ResponseJson = ex.InnerException.Message + " " + ex.Message,
                Status = "Error",
                IsError = true
            };

            _systemLogService.Create(systemErrorLog);

            return await (await new Result()
                    .SetDataAsync(false))
                .SetErrorAsync("Record failed to assign.");
        }
        return await (await new Result()
                .SetDataAsync(true))
            .SetSuccessAsync("Record assigned successfully.");
    }

    /// <summary>
    /// Get Current Version
    /// </summary>
    /// <returns></returns>
    public async Task<Version> GetCurrentVersion()
    {
        try
        {
            var data = _versionRepository
                .Get()
                .Where(x => x.IsCurrentVersion)
                .FirstOrDefault();

            return await Task.FromResult(data);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred", ex);
        }
    }
}
