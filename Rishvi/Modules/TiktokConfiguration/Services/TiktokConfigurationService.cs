using CsvHelper;

using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.EbayCategories.Models;
using Rishvi.Modules.ErrorLogs.Services;
using Rishvi.Modules.TiktokConfiguration.CacheManagers;
using Rishvi.Modules.TiktokConfiguration.Models;
using Rishvi.Modules.TiktokConfiguration.Models.DTOs;
using Rishvi.Modules.TiktokConfiguration.Validators;

using System.Data.SqlClient;

namespace Rishvi.Modules.TiktokConfiguration.Services;

/// <summary>
/// Service responsible for managing TiktokConfiguration
/// </summary>
public class TiktokConfigurationService : ITiktokConfigurationService
{
    private readonly ConnectionStringSettings _connectionStringSettings;
    private readonly IRepository<EbayCategory> _ebayCategoryRepository;
    private readonly IRepository<TiktokEbayCategoryMapping> _tiktokEbayCategoryMappingRepository;
    private readonly IRepository<Models.TiktokConfiguration> _tiktokConfigurationRepository;
    private readonly IRepository<Tiktok.Models.TiktokCategory> _tiktokRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly TiktokConfigurationCreateValidator _tiktokConfigurationCreateValidator;
    private readonly TiktokConfigurationEditValidator _tiktokConfigurationEditValidator;
    public readonly ISystemLogService _systemLogService;

    public TiktokConfigurationService(
        IRepository<TiktokEbayCategoryMapping> tiktokEbayCategoryMappingRepository,
        IRepository<Models.TiktokConfiguration> tiktokConfigurationRepository,
        IRepository<Tiktok.Models.TiktokCategory> tiktokRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        TiktokConfigurationCreateValidator tiktokConfigurationCreateValidator,
        TiktokConfigurationEditValidator tiktokConfigurationEditValidator,
        IRepository<EbayCategory> ebayCategoryRepository,
        IOptions<ConnectionStringSettings> connectionStrings
        )
    {
        _connectionStringSettings = connectionStrings.Value;
        _tiktokConfigurationRepository = tiktokConfigurationRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _tiktokConfigurationCreateValidator = tiktokConfigurationCreateValidator;
        _tiktokConfigurationEditValidator = tiktokConfigurationEditValidator;
        _tiktokRepository = tiktokRepository;
        _ebayCategoryRepository = ebayCategoryRepository;
        _tiktokEbayCategoryMappingRepository = tiktokEbayCategoryMappingRepository;
    }

    /// <summary>
    /// Create TiktokConfiguration
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(TiktokConfigurationCreateDto dto, IHeaderDictionary header)
    {
        var result = await _tiktokConfigurationCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var createdById = DeserializeToken.GetLoggedInUserId(header);

        var entity = _mapper.Map<Models.TiktokConfiguration>(dto);
        entity.IsActive = true;
        entity.CreatedById = createdById;

        await _tiktokConfigurationRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Create TiktokEbayCategoryMapping
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateTiktokEbayCategoryMappingAsync(List<string> dto, IHeaderDictionary header)
    {
        if (dto == null || dto.Count == 0)
        {
            return await new Result()
                .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
        }

        var createdById = DeserializeToken.GetLoggedInUserId(header);

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd1 = new SqlCommand("truncate table TiktokEbayCategoryMapping", conn);
            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
        }

        foreach (var data in dto)
        {
            TiktokEbayCategoryMapping tiktokEbayCategoryMapping = new TiktokEbayCategoryMapping();

            var slitData = data.Split(',');
            tiktokEbayCategoryMapping.TiktokCategoryMappingId = new Guid(slitData[0]);
            tiktokEbayCategoryMapping.EbayCategoryMappingId = new Guid(slitData[1]);
            tiktokEbayCategoryMapping.IsActive = true;
            tiktokEbayCategoryMapping.CreatedById = createdById;

            await _tiktokEbayCategoryMappingRepository.AddAsync(tiktokEbayCategoryMapping);
        }

        await _unitOfWork.CommitAsync();

        ClearCache();

        return await new Result()
            .SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Get TiktokMapping
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetTiktokMappingAsync()
    {

        var entity = await _tiktokEbayCategoryMappingRepository
            .AsNoTracking()
            .Where(s => s.IsActive)
            .ToListAsync();

        if (entity != null)
        {
            return await new Result()
                .SetDataAsync(entity);
        }
        else
        {
            return await new Result()
                .SetErrorAsync(Messages.RecordNotFound);
        }
    }

    /// <summary>
    /// Edit TiktokConfiguration
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(TiktokConfigurationEditDto dto, IHeaderDictionary header)
    {
        dto ??= new TiktokConfigurationEditDto();

        var result = await _tiktokConfigurationEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }
        
        var entity = await _tiktokConfigurationRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _tiktokConfigurationRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Get TiktokConfiguration
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAsync()
    {

        var entity = await _tiktokConfigurationRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IsActive);

        if (entity != null)
        {
            return await new Result()
                .SetDataAsync(entity);
        }
        else
        {
            return await new Result()
                .SetErrorAsync(Messages.RecordNotFound);
        }
    }

    /// <summary>
    /// Get All Tiktok
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllTiktok()
    {
        

        var results = _tiktokRepository
            .AsNoTracking()
            .Select(s => new KeyValueDto()
            {
                Key = s.Id.ToString(),
                Value = string.Format("{0} - {1}", s.CategoryName, s.CategoryCode)
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get All Ebay Category
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllEbayCategoryAsync()
    {
        var results = _ebayCategoryRepository
            .AsNoTracking()
            .Select(s => new KeyValueDto()
            {
                Key = s.Id.ToString(),
                Value = string.Format("{0} - {1}", s.EbayCategoryName, s.EbayCategoryCode)
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Clear Cache
    /// </summary>
    private static void ClearCache()
    {
        TiktokConfigurationCacheManager.ClearCache();
    }
}
