using Rishvi.Modules.BrandLookupPercentages.CacheManagers;
using Rishvi.Modules.BrandLookupPercentages.Filters;
using Rishvi.Modules.BrandLookupPercentages.ListOrders;
using Rishvi.Modules.BrandLookupPercentages.Models;
using Rishvi.Modules.BrandLookupPercentages.Models.DTOs;
using Rishvi.Modules.BrandLookupPercentages.Validators;
using Rishvi.Modules.Core.Helpers;

using System.Data.Common;

namespace Rishvi.Modules.BrandLookupPercentages.Services;

/// <summary>
/// Service for handling brand lookup percentage.
/// </summary>
public class BrandLookupPercentageService : IBrandLookupPercentageService
{
    private readonly IRepository<BrandLookupPercentage> _brandLookupPercentageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly BrandLookupPercentageCreateValidator _brandLookupPercentageCreateValidator;
    private readonly BrandLookupPercentageEditValidator _brandLookupPercentageEditValidator;
    private readonly BrandLookupPercentageDeleteValidator _brandLookupPercentageDeleteValidator;
    private SqlContext _context { get; }

    public BrandLookupPercentageService(
        IRepository<BrandLookupPercentage> brandLookupPercentageRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        BrandLookupPercentageCreateValidator brandLookupPercentageCreateValidator,
        BrandLookupPercentageEditValidator brandLookupPercentageEditValidator,
        BrandLookupPercentageDeleteValidator brandLookupPercentageDeleteValidator,
        SqlContext context)
    {
        _brandLookupPercentageRepository = brandLookupPercentageRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _brandLookupPercentageCreateValidator = brandLookupPercentageCreateValidator;
        _brandLookupPercentageEditValidator = brandLookupPercentageEditValidator;
        _brandLookupPercentageDeleteValidator = brandLookupPercentageDeleteValidator;
        _context = context;
    }

    /// <summary>
    /// List brand lookup percentage.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(BrandLookupPercentageFilterDto dto)
    {
        var filter = dto ?? new BrandLookupPercentageFilterDto();

        var query = _brandLookupPercentageRepository.AsNoTracking();

        query = new BrandLookupPercentageFilter(query, filter)
            .FilteredQuery();
        query = new BrandLookupPercentageListOrder(query, filter)
            .OrderByQuery();

        var data = query.Select(s => new BrandLookupPercentageListDto()
        {
            Id = s.Id,
            BrandId = s.BrandId,
            BrandName = s.Brand.BrandName,
            Percentage = s.Percentage,
            CreatedAt = s.CreatedAt,
            CreatedBy = s.CreatedBy.Name,
            CreatedById = s.CreatedById
        });

        var result = await new Result()
            .SetPagingAsync(filter, data.Count());

        result.Data = data
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Delete brand lookup percentage.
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

        var result = await _brandLookupPercentageDeleteValidator
            .ValidateResultAsync(dto?.Ids);

        if (!result.Success)
            return result;

        foreach (var id in dto.Ids)
        {
            await _brandLookupPercentageRepository.DeleteAsync(id);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordDelete, dto.Ids.Count);
    }

    /// <summary>
    /// Create brand lookup percentage.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(BrandLookupPercentageCreateDto dto, IHeaderDictionary header)
    {
        var result = await _brandLookupPercentageCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var isExist = _brandLookupPercentageRepository
            .AsNoTracking()
            .Any(a => a.BrandId == dto.BrandId);

        if (isExist)
        {
            return await new Result()
                .SetErrorAsync("This brand percentage is already exist.");
        }

        var entity = _mapper.Map<BrandLookupPercentage>(dto);

        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _brandLookupPercentageRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Get brand lookup percentage by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        
        var brandLookupPercentageEditDto = new BrandLookupPercentageEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(brandLookupPercentageEditDto);
        }

        var entity = await _brandLookupPercentageRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        brandLookupPercentageEditDto = _mapper.Map<BrandLookupPercentageEditDto>(entity);

        return await new Result()
            .SetDataAsync(brandLookupPercentageEditDto);
    }

    /// <summary>
    /// Edit brand lookup percentage.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(BrandLookupPercentageEditDto dto)
    {
        dto ??= new BrandLookupPercentageEditDto();

        var result = await _brandLookupPercentageEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _brandLookupPercentageRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);

        await _brandLookupPercentageRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Clear cache.
    /// </summary>
    private static void ClearCache()
    {
        BrandLookupPercentageCacheManager.ClearCache();
    }

    /// <summary>
    /// Import price suggestion.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportPriceSuggestionAsync(List<PriceSuggestionImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var sizeList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertPriceSuggestion")
                .WithSqlParam("json", JsonConvert.SerializeObject(sizeList));

            var insertresult = await DbHelper
                .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync("Data has been imported successfully.");
    }
}
