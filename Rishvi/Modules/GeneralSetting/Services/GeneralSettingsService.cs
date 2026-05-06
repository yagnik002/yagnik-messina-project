using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.GeneralSetting.Models.DTOs;
using Rishvi.Modules.Linnwork.Services;
using Rishvi.Modules.RecurringCronJobs.Models;

namespace Rishvi.Modules.GeneralSetting.Services;

/// <summary>
/// Service responsible for managing general settings.
/// </summary>
public class GeneralSettingsService : IGeneralSettingsService
{
    private readonly IRepository<GeneralSettings> _generalSettingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<RecurringCronJob> _recurringCronJobRepository;
    private readonly ISkuImportService _skuImportService;
    private readonly IFetchSkuBinRackService _fetchSkuBinRackService;
    private readonly IFetchSkuReadyToListService _fetchSkuReadyToListService;
    private readonly IHelloWorldService _helloWorldService;

    private readonly RecurringJobOptions _options = new()
    {
        TimeZone = TimeZoneInfo.Utc
    };
    
    public GeneralSettingsService(
        IRepository<GeneralSettings> generalSettingRepository,
        IUnitOfWork unitOfWork,
        IRepository<RecurringCronJob> recurringCronJobRepository,
        ISkuImportService skuImportService,
        IFetchSkuBinRackService fetchSkuBinRackService,
        IFetchSkuReadyToListService fetchSkuReadyToListService,
        IHelloWorldService helloWorldService)
    {
        _generalSettingRepository = generalSettingRepository;
        _unitOfWork = unitOfWork;
        _recurringCronJobRepository = recurringCronJobRepository;
        _skuImportService = skuImportService;
        _fetchSkuBinRackService = fetchSkuBinRackService;
        _fetchSkuReadyToListService = fetchSkuReadyToListService;
        _helloWorldService = helloWorldService;
    }

    /// <summary>
    /// List all general settings
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(GeneralSettingFilterDto dto)
    {
        var query = _generalSettingRepository
            .AsNoTracking()
            .Where(w => w.IsActive)
            .Select(t => new GeneralSettingListDto
            {
                Id = t.Id,
                Key = t.Key,
                Value = t.Value,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            });

        var result = new Result();
        result.Data = query.ToList();
        return await Task.FromResult(result);
    }

    /// <summary>
    /// Edit general settings
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(List<GeneralSettingEditDto> dto)
    {
        var isRecurringJobTimeUpdatedForImportSkuToLinnworks = false;
        var newRecurringJobTimeValueForImportSkuToLinnworks = 0;
        
        var isRecurringJobTimeUpdatedForFetchSkuBinRackLinnworks = false;
        var newRecurringJobTimeValueForFetchSkuBinRackLinnworks = 0;
        
        var isRecurringJobTimeUpdatedForFetchSkuReadyToListLinnworks = false;
        var newRecurringJobTimeValueForFetchSkuReadyToListLinnworks = 0;
        
        var isRecurringJobTimeUpdatedForHelloWorld = false;
        var newRecurringJobTimeValueForHelloWorld = 0;

        foreach (var item in dto)
        {
            var entity = await _generalSettingRepository
                .AsNoTracking()
                .FirstAsync(s => s.Id == item.Id);
            
            if (entity.Key == HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_KEY && entity.Value != item.value)
            {
                isRecurringJobTimeUpdatedForImportSkuToLinnworks = true;
                newRecurringJobTimeValueForImportSkuToLinnworks = int.Parse(item.value);
            }
            else if (entity.Key == HangfireJobConstants.FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_KEY && entity.Value != item.value)
            {
                isRecurringJobTimeUpdatedForFetchSkuBinRackLinnworks = true;
                newRecurringJobTimeValueForFetchSkuBinRackLinnworks = int.Parse(item.value);
            }
            else if (entity.Key == HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_KEY && entity.Value != item.value)
            {
                isRecurringJobTimeUpdatedForFetchSkuReadyToListLinnworks = true;
                newRecurringJobTimeValueForFetchSkuReadyToListLinnworks = int.Parse(item.value);
            }
            else if (entity.Key == HangfireJobConstants.HELLO_WORLD_JOB_INTERVAL_IN_HOURS_KEY && entity.Value != item.value)
            {
                isRecurringJobTimeUpdatedForHelloWorld = true;
                newRecurringJobTimeValueForHelloWorld = int.Parse(item.value);
            }

            entity.Value = item.value;
            entity.UpdatedAt = DateTime.Now;
            _generalSettingRepository.Update(entity);
        }
        await _unitOfWork.CommitAsync();

        if (isRecurringJobTimeUpdatedForImportSkuToLinnworks)
        {
            var recurringJobDetails = await _recurringCronJobRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.HangfireId == HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE);

            if (recurringJobDetails is { IsActive: true })
            {
                UpdateImportSkuToLinnworksRecurringJobInterval(newRecurringJobTimeValueForImportSkuToLinnworks);
            }
        }
        else if (isRecurringJobTimeUpdatedForFetchSkuBinRackLinnworks)
        {
            var recurringJobDetails = await _recurringCronJobRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.HangfireId == HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE);

            if (recurringJobDetails is { IsActive: true })
            {
                UpdateFetchSkuBinRackRecurringJobInterval(newRecurringJobTimeValueForFetchSkuBinRackLinnworks);
            }
        }
        if (isRecurringJobTimeUpdatedForFetchSkuReadyToListLinnworks)
        {
            var recurringJobDetails = await _recurringCronJobRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.HangfireId == HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE);

            if (recurringJobDetails is { IsActive: true })
            {
                UpdateFetchSkuReadyToListRecurringJobInterval(newRecurringJobTimeValueForFetchSkuReadyToListLinnworks);
            }
        }
        else if (isRecurringJobTimeUpdatedForHelloWorld)
        {
            var recurringJobDetails = await _recurringCronJobRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.HangfireId == HangfireJobConstants.HELLO_WORLD_JOB_CODE);

            if (recurringJobDetails is { IsActive: true })
            {
                UpdateHelloWorldRecurringJobInterval(newRecurringJobTimeValueForHelloWorld);
            }
        }

        return await new Result()
            .SetSuccessAsync(Messages.RecordSaved);
    }

    /// <summary>
    /// Add or updates a Recurring job for ImportSkuToLinnworks
    /// </summary>
    /// <param name="hours"></param>
    private void UpdateImportSkuToLinnworksRecurringJobInterval(int hours)
    {
        var cronExpression = hours.GetCronExpressionForEveryHours();

        RecurringJob.AddOrUpdate(
            HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE,
            () => _skuImportService.ImportAllScheduledSku(),
            cronExpression,
            _options);
    }
    
    /// <summary>
    /// Add or updates a Recurring job for FetchSkuBinRack
    /// </summary>
    /// <param name="hours"></param>
    private void UpdateFetchSkuBinRackRecurringJobInterval(int hours)
    {
        var cronExpression = hours.GetCronExpressionForEveryHours();

        RecurringJob.AddOrUpdate(
            HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE,
            () => _fetchSkuBinRackService.FetchSkuBinRacks(),
            cronExpression,
            _options);
    }
    
    /// <summary>
    /// Add or updates a Recurring job for FetchSkuReadyToList
    /// </summary>
    /// <param name="hours"></param>
    private void UpdateFetchSkuReadyToListRecurringJobInterval(int hours)
    {
        var cronExpression = hours.GetCronExpressionForEveryHours();

        RecurringJob.AddOrUpdate(
            HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE,
            () => _fetchSkuReadyToListService.FetchSkuReadyToList(),
            cronExpression,
            _options);
    }
    
    /// <summary>
    /// Add or updates a Recurring job for HelloWorld
    /// </summary>
    /// <param name="hours"></param>
    private void UpdateHelloWorldRecurringJobInterval(int hours)
    {
        var cronExpression = hours.GetCronExpressionForEveryHours();

        RecurringJob.AddOrUpdate(
            HangfireJobConstants.HELLO_WORLD_JOB_CODE,
            () => _helloWorldService.RunHelloWorld(),
            cronExpression,
            _options);
    }
}
