using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.BrandTagsManagement.CacheManagers;
using Rishvi.Modules.BrandTagsManagement.Filters;
using Rishvi.Modules.BrandTagsManagement.ListOrders;
using Rishvi.Modules.BrandTagsManagement.Models.DTOs;
using Rishvi.Modules.BrandTagsManagement.Validators;
using Rishvi.Modules.LookUps.Models;
using Rishvi.Modules.AdminUsers.Services;


namespace Rishvi.Modules.BrandTagsManagement.Services;

/// <summary>
/// Service for handling brand tags.
/// </summary>
public class BrandTagsAdminService : IBrandTagsAdminService
{
    private readonly IRepository<Models.BrandTags> _brandTagsRepository;
    private readonly IRepository<LookUp> _brandRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly BrandTagsCreateValidator _brandTagsCreateValidator;
    private readonly BrandTagsEditValidator _brandTagsEditValidator;
    private readonly BrandTagsDeleteValidator _brandTagsDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly IRepository<Tags.Models.Tags> _tagsRepository;
    private SqlContext _context { get; }

    public BrandTagsAdminService(
        IRepository<Models.BrandTags> brandTagsRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        BrandTagsCreateValidator brandTagsCreateValidator,
        BrandTagsEditValidator brandTagsEditValidator,
        BrandTagsDeleteValidator brandTagsDeleteValidator,
        IAdminUserService adminUserService,
        IRepository<LookUp> brandRepository,
        IRepository<Tags.Models.Tags> tagsRepository,
        SqlContext context)
    {
        _brandTagsRepository = brandTagsRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _brandTagsCreateValidator = brandTagsCreateValidator;
        _brandTagsEditValidator = brandTagsEditValidator;
        _brandTagsDeleteValidator = brandTagsDeleteValidator;
        _adminUserService = adminUserService;
        _brandRepository = brandRepository;
        _context = context;
        _tagsRepository = tagsRepository;
    }

    /// <summary>
    /// List brand tags.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(BrandTagsFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new BrandTagsFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _brandTagsRepository
            .AsNoTracking()
            .Include(x => x.Brand)
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId && w.Brand.BrandName.ToLower().Contains(dto.BrandName.ToLower()))
            .Select(t => new BrandTagsListDto
            {
                Id = t.Id,
                BrandName = t.Brand.BrandName,
                Tags = t.TagsId,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new BrandTagsManagementFilter(query, filter)
            .FilteredQuery();
        query = new BrandTagsManagementListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        foreach (var d in result.Data)
        {
            string tagIds = d.Tags;
            var tagsList = tagIds.Split(',');

            List<string> tags = new List<string>();

            foreach (string rec in tagsList)
            {
                var tag = _tagsRepository
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == new Guid(rec));

                if (tag != null)
                {
                    tags.Add(tag.TagsName);
                }
            }
            if (tags.Count > 0)
            {
                tags = tags.Distinct().ToList();
                d.Tags = string.Join(",", tags);
            }
        }
        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create brand tags.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(BrandTagsCreateDto dto, IHeaderDictionary header)
    {
        var result = await _brandTagsCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<Models.BrandTags>(dto);
        entity.Id = Guid.NewGuid();
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _brandTagsRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit brand tags.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(BrandTagsEditDto dto)
    {
        dto ??= new BrandTagsEditDto();

        var result = await _brandTagsEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _brandTagsRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);

        await _brandTagsRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Delete brand tags.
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

            var result = await _brandTagsDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            foreach (var id in dto.Ids)
            {
                await _brandTagsRepository.DeleteAsync(id);
            }

            await _unitOfWork.CommitAsync();

            ClearCache();

            return await new Result()
                .SetData(true)
                .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");
        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get brand tags by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var tagsEditDto = new BrandTagsEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(tagsEditDto);
        }

        var entity = await _brandTagsRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        tagsEditDto = _mapper.Map<BrandTagsEditDto>(entity);

        return await new Result()
            .SetDataAsync(tagsEditDto);
    }

    /// <summary>
    /// Get tags by brand id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<List<string>> GetTagsByBrandId(Guid id)
    {
        List<string> tags = new();

        var tagIds = await _brandTagsRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.BrandId == id);

        var tagsList = tagIds?.TagsId?.Split(',');

        if (tagsList?.Length > 0)
        {
            foreach (string rec in tagsList)
            {
                var tage = _tagsRepository
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Id == new Guid(rec));

                if (tage != null)
                {
                    tags.Add(tage.TagsName);
                }
            }
        }

        return tags.Distinct().ToList();
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        BrandTagsManagementCacheManager.ClearCache();
    }

    /// <summary>
    /// Get all brand.
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllBrand()
    {
        var brands = _brandRepository
            .AsNoTracking()
            .Where(w => w.IsActive && w.LookUpMasterId == 1)
            .OrderBy(x => x.BrandName)
            .Select(t => new
            {
                Id = t.Id,
                BrandName = t.BrandName
            });

        return await new Result()
            .SetDataAsync(brands);
    }
}
