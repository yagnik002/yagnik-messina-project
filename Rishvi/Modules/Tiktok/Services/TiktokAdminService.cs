using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Tiktok.Validators;
using Rishvi.Modules.Tiktok.CacheManagers;
using Rishvi.Modules.Tiktok.Filters;
using Rishvi.Modules.Tiktok.ListOrders;
using Rishvi.Modules.Tiktok.Models.DTOs;
using Rishvi.Modules.TiktokConfiguration.Models;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.Tiktok.Services;


/// <summary>
/// Service responsible for managing TiktokCategory entities.
/// </summary>
public class TiktokAdminService : ITiktokAdminService
{
    private readonly IRepository<Models.TiktokCategory> _tiktokRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TiktokCreateValidator _tiktokCreateValidator;
    private readonly TiktokEditValidator _tiktokEditValidator;
    private readonly TiktokDeleteValidator _tiktokDeleteValidator;
    private readonly IRepository<TiktokEbayCategoryMapping> _tiktokEbayCategoryMappingRepository;
    private SqlContext _context { get; }

    public TiktokAdminService(
        IRepository<Models.TiktokCategory> tiktokRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        TiktokCreateValidator tiktokCreateValidator,
        TiktokEditValidator tiktokEditValidator,
        TiktokDeleteValidator tiktokDeleteValidator,
        IRepository<TiktokEbayCategoryMapping> tiktokEbayCategoryMappingRepository,
        SqlContext context)
    {
        _tiktokRepository = tiktokRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tiktokCreateValidator = tiktokCreateValidator;
        _tiktokEditValidator = tiktokEditValidator;
        _tiktokDeleteValidator = tiktokDeleteValidator;
        _tiktokEbayCategoryMappingRepository = tiktokEbayCategoryMappingRepository;

        _context = context;
    }

    /// <summary>
    /// Lists TiktokCategory entities.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(
        TiktokFilterDto dto,
        IHeaderDictionary header)
    {
        var filter = dto ?? new TiktokFilterDto();

        var query = _tiktokRepository
            .AsNoTracking()
            .Select(t => new TiktokListDto
            {
                Id = t.Id,
                CategoryName = t.CategoryName,
                CategoryCode = t.CategoryCode,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new TiktokFilter(query, filter).FilteredQuery();
        query = new TiktokListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Gets TiktokCategory key-value pairs.
    /// </summary>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetTiktokKeyValue(IHeaderDictionary header)
    {
        var result = _tiktokRepository
            .AsNoTracking()
            .Select(t => new TiktokListDto
            {
                Id = t.Id,
                CategoryName = t.CategoryName,
                CategoryCode = t.CategoryCode,
            });

        return await new Result().SetDataAsync(result);
    }

    /// <summary>
    /// Creates a new TiktokCategory entity.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(TiktokCreateDto dto, IHeaderDictionary header)
    {
        var result = await _tiktokCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<Models.TiktokCategory>(dto);
        entity.IsActive = true;
        entity.Id = Guid.NewGuid();
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _tiktokRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edits an existing TiktokCategory entity.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TiktokEditDto dto)
    {
        dto ??= new TiktokEditDto();

        var result = await _tiktokEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _tiktokRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _tiktokRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Deletes TiktokCategory entities.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        try
        {
            if (dto == null || dto.Ids.Count == 0)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            var result = await _tiktokDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            int deleted = 0;
            int notdeleted = 0;

            foreach (var id in dto.Ids)
            {
                var alreadyUsed = await _tiktokEbayCategoryMappingRepository
                    .AsNoTracking()
                    .AnyAsync(x => x.TiktokCategoryMappingId == id);

                if (!alreadyUsed)
                {
                    await _tiktokRepository.DeleteAsync(id);
                    deleted++;
                }
                else
                    notdeleted++;

            }

            await _unitOfWork.CommitAsync();

            ClearCache();

            if (notdeleted > 0)
                return await new Result()
                    .SetData(false)
                    .SetSuccessAsync("Total " + deleted + " record(s) has been deleted and " + notdeleted + " record(s) not deleted because it is used with other records.");
            else
                return await new Result()
                    .SetData(true)
                    .SetSuccessAsync("Total " + deleted + " record(s) has been deleted.");

        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Gets a TiktokCategory entity by its id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>

    public async Task<Result> EditDeleteAsync(Guid id, Guid deleteId)
    {
        if (deleteId == id)
            return await new Result()
                .SetData(false)
                .SetErrorAsync("Record should be different");

        var entity = await _tiktokEbayCategoryMappingRepository
            .AsNoTracking()
            .Where(s => s.TiktokCategoryMappingId == deleteId)
            .ToListAsync();

        if (entity == null)
        {
            return new Result() { Success = false };
        }

        foreach (var ent in entity)
        {
            ent.TiktokCategoryMappingId = id;
        }

        await _tiktokEbayCategoryMappingRepository.UpdateListAsync(entity);
        await _unitOfWork.CommitAsync();

        ClearCache();

        await _tiktokRepository.DeleteAsync(deleteId);
        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetData(true)
            .SetSuccessAsync("Record assigned successfully.");

    }
    public async Task<Result> ByIdAsync(Guid id)
    {
        var tiktokEditDto = new TiktokEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(tiktokEditDto);
        }

        var entity = await _tiktokRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        tiktokEditDto = _mapper.Map<TiktokEditDto>(entity);

        return await new Result()
            .SetDataAsync(tiktokEditDto);

    }

    /// <summary>
    /// Clears the cache.
    /// </summary>
    private static void ClearCache()
    {
        TiktokCacheManager.ClearCache();
    }
}
