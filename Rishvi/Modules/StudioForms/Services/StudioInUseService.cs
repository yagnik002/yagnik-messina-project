using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.StudioForms.ListOrders;
using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Services;

/// <summary>
/// Service for handling studio in use.
/// </summary>
public class StudioInUseService : IStudioInUseService
{
    private readonly IRepository<StudioInUse> _studioInUseRepository;
    private readonly IRepository<AdminUser> _userRepository;
    private readonly IRepository<LookUp> _lookupRository;
    private readonly IUnitOfWork _unitOfWork;

    public StudioInUseService(
        IRepository<StudioInUse> studioInUseRepository,
        IUnitOfWork unitOfWork,
        IRepository<AdminUser> userRepository,
        IRepository<LookUp> lookupRository)
    {
        _studioInUseRepository = studioInUseRepository;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _lookupRository = lookupRository;
    }

    /// <summary>
    /// Get All Studio In Use
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllStudioInUse()
    {
        var data = _studioInUseRepository
            .AsNoTracking()
            .Select(s => s.StudioId)
            .ToList();

        var result = await new Result()
            .SetSuccessAsync("Success");

        result.Data = data;

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Add Studio In Use
    /// </summary>
    /// <param name="studioId"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> AddStudioInUse(Guid studioId, IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        var isExist = _studioInUseRepository
            .AsNoTracking()
            .Any(a => a.StudioId == studioId);

        if (!isExist)
        {
            var entity = new StudioInUse()
            {
                StudioId = studioId,
                CreatedById = loggedInUserId
            };

            await _studioInUseRepository.AddAsync(entity);

            await _unitOfWork.CommitAsync();

            return await new Result()
                .SetSuccessAsync(Messages.RecordSaved);
        }
        else
        {
            return await new Result()
                .SetErrorAsync("This Studio Form is already under use by other user.");
        }
    }

    /// <summary>
    /// Remove Studio In Use
    /// </summary>
    /// <param name="studioId"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> RemoveStudioInUse(Guid studioId, IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);

        var entity = _studioInUseRepository
            .AsNoTracking()
            .FirstOrDefault(a => a.StudioId == studioId && a.CreatedById == loggedInUserId);

        if (entity != null)
        {
            await _studioInUseRepository.DeleteAsync(entity.Id);

            await _unitOfWork.CommitAsync();
        }

        return await new Result()
            .SetSuccessAsync("Total 1 record(s) has been deleted.");
    }

    /// <summary>
    /// List Studio In Use
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(StudioInUseFilterDto filterDto, IHeaderDictionary header)
    {
        try
        {
            var filter = filterDto ?? new StudioInUseFilterDto();


            var query = _studioInUseRepository
                .AsNoTracking()
                .Select(s => new StudioInUseListDto()
                {
                    Id = s.Id,
                    UserName = _userRepository.AsNoTracking().FirstOrDefault(w => w.Id == s.CreatedById).Name,
                    StudioName = _lookupRository.AsNoTracking().FirstOrDefault(w => w.Id == s.StudioId).BrandName
                });

            query = new StudioInUseListOrder(query, filter)
                .OrderByQuery();

            var result = await new Result()
                .SetPagingAsync(filter, query.Count());

            result.Data = query.AsQueryable()
                .ToPaged(result.Paging.Page, result.Paging.Size)
                .ToList();

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred", ex);
        }
    }

    /// <summary>
    /// Delete Studio In Use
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
        var deleteIds = _studioInUseRepository
            .AsNoTracking()
            .Where(a => dto.Ids.Contains(a.Id)).Select(s => s.Id)
            .ToList();

        if (deleteIds.Count > 0)
        {
            foreach (var item in deleteIds)
            {
                await _studioInUseRepository.DeleteAsync(item);
            }
            await _unitOfWork.CommitAsync();
        }

        return await new Result()
            .SetSuccessAsync("Total " + deleteIds.Count + " record(s) has been deleted.");

    }
}
