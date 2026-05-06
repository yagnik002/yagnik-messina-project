using Hangfire;
using Hangfire.Storage;

using Microsoft.EntityFrameworkCore;

using Rishvi.Modules.Core;
using Rishvi.Modules.Core.Constants;
using Rishvi.Modules.Core.Content;
using Rishvi.Modules.Core.Data;
using Rishvi.Modules.Core.Extensions;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.DatabaseForms.Services;
using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.Linnwork.Services;
using Rishvi.Modules.PricingDiscounters.Services;
using Rishvi.Modules.RecurringCronJobs.Filters;
using Rishvi.Modules.RecurringCronJobs.ListOrders;
using Rishvi.Modules.RecurringCronJobs.Models;
using Rishvi.Modules.RecurringCronJobs.Models.DTOs;
using Rishvi.Modules.ShopifyPricingDiscounters.Services;
using Rishvi.Modules.ShopifyProductReport.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi.Modules.RecurringCronJobs.Services;

public class RecurringCronJobsService : IRecurringCronJobsService
{
    private readonly IRepository<RecurringCronJob> _recurringCronJobRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDatabaseFormService _databaseFormService;
    private readonly ISyncChannelService _syncChannelService;
    private readonly IPriceSoldSyncService _priceSoldSyncService;
    private readonly ISyncArchivedDatabaseFormService _syncArchivedDatabaseFormService;
    private readonly ISyncEbayService _ebaySyncService;
    private readonly IImportConfigurationService _importConfigurationService;
    private readonly ISyncShopifylistingService _syncShopifylistingService;
    private readonly ISyncArchivedStudioFormService _syncArchivedStudioFormService;
    private readonly IPricingDiscounterService _pricingDiscounterService;
    private readonly IShopifyPricingDiscounterService _shopifyPricingDiscounterService;
    private readonly ISyncExtendedPropertiesService _syncExtendedPropertiesService;
    private readonly ISkuImportService _skuImportService;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;
    private readonly IFetchSkuBinRackService _fetchSkuBinRackService;
    private readonly IFetchSkuReadyToListService _fetchSkuReadyToListService;
    private readonly IHelloWorldService _helloWorldService;
    private readonly IShopifyProductReportService _shopifyProductReportService;
    private readonly IImageEnhancementService _imageEnhancementService;
    public RecurringCronJobsService(IRepository<RecurringCronJob> recurringCronJobRepository, IUnitOfWork unitOfWork, IDatabaseFormService databaseFormService, ISyncChannelService syncChannelService, IPriceSoldSyncService priceSoldSyncService, ISyncArchivedDatabaseFormService syncArchivedDatabaseFormService, ISyncEbayService ebaySyncService, IImportConfigurationService importConfigurationService, ISyncShopifylistingService syncShopifylistingService, ISyncArchivedStudioFormService syncArchivedStudioFormService, IPricingDiscounterService pricingDiscounterService, IShopifyPricingDiscounterService shopifyPricingDiscounterService, ISyncExtendedPropertiesService syncExtendedPropertiesService, ISkuImportService skuImportService, IRepository<GeneralSettings> generalSettingsRepository,
        IFetchSkuBinRackService fetchSkuBinRackService,
        IFetchSkuReadyToListService fetchSkuReadyToListService,
        IHelloWorldService helloWorldService,
        IShopifyProductReportService shopifyProductReportService)
    {
        this._recurringCronJobRepository = recurringCronJobRepository;
        this._unitOfWork = unitOfWork;
        this._databaseFormService = databaseFormService;
        this._syncChannelService = syncChannelService;
        this._priceSoldSyncService = priceSoldSyncService;
        this._syncArchivedDatabaseFormService = syncArchivedDatabaseFormService;
        this._ebaySyncService = ebaySyncService;
        this._importConfigurationService = importConfigurationService;
        this._syncShopifylistingService = syncShopifylistingService;
        this._syncArchivedStudioFormService = syncArchivedStudioFormService;
        this._pricingDiscounterService = pricingDiscounterService;
        this._shopifyPricingDiscounterService = shopifyPricingDiscounterService;
        this._syncExtendedPropertiesService = syncExtendedPropertiesService;
        this._skuImportService = skuImportService;
        _generalSettingsRepository = generalSettingsRepository;
        _fetchSkuBinRackService = fetchSkuBinRackService;
        _fetchSkuReadyToListService = fetchSkuReadyToListService;
        _helloWorldService = helloWorldService;
        _shopifyProductReportService = shopifyProductReportService;
    }


    public async Task<Result> CreateIfNotExistsAsync(string hangfireJobCode, string jobTitle, IHeaderDictionary header)
    {
        Result result = new();
        RecurringCronJob entity = await this._recurringCronJobRepository.AsNoTracking().FirstOrDefaultAsync(s => s.HangfireId == hangfireJobCode);
        if (entity == null)
        {
            var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
            entity = new RecurringCronJob
            {
                HangfireId = hangfireJobCode,
                CreatedAt = DateTime.Now,
                RecurringCronJobTitle = jobTitle,
                IsActive = true,
                CreatedById = loggedInUserId
            };
            await _recurringCronJobRepository.AddAsync(entity);
            await this._unitOfWork.CommitAsync();
        }

        if (string.Equals(hangfireJobCode, HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            var generalSettings = await _generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Key == HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_KEY);

            var intervalInHours = generalSettings?.Value != null
                ? int.Parse(generalSettings.Value)
                : HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

            var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

            CreateHangfireJob(hangfireJobCode, cronExpression);
        }
        else if (string.Equals(hangfireJobCode, HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            var generalSettings = await _generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Key == HangfireJobConstants.FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_KEY);

            var intervalInHours = generalSettings?.Value != null
                ? int.Parse(generalSettings.Value)
                : HangfireJobConstants.FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

            var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

            CreateHangfireJob(hangfireJobCode, cronExpression);
        }
        else if (string.Equals(hangfireJobCode, HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            var generalSettings = await _generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Key == HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_INTERVAL_IN_HOURS_KEY);

            var intervalInHours = generalSettings?.Value != null
                ? int.Parse(generalSettings.Value)
                : HangfireJobConstants.START_IMAGE_ENHANCEMENT_MIN_PERCENT_INTERVAL_IN_HOURS_DEFAULT_VALUE;

            var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

            CreateHangfireJob(hangfireJobCode, cronExpression);
        }
        else if (string.Equals(hangfireJobCode, HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            var generalSettings = await _generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Key == HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_KEY);

            var intervalInHours = generalSettings?.Value != null
                ? int.Parse(generalSettings.Value)
                : HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

            var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

            CreateHangfireJob(hangfireJobCode, cronExpression);
        }
        else if (string.Equals(hangfireJobCode, HangfireJobConstants.HELLO_WORLD_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            var generalSettings = await _generalSettingsRepository
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Key == HangfireJobConstants.HELLO_WORLD_JOB_INTERVAL_IN_HOURS_KEY);

            var intervalInHours = generalSettings?.Value != null
                ? int.Parse(generalSettings.Value)
                : HangfireJobConstants.HELLO_WORLD_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

            var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

            CreateHangfireJob(hangfireJobCode, cronExpression);
        }
        else
        {
            CreateHangfireJob(hangfireJobCode);
        }

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }


    public async Task<Result> ListAsync(RecurringCronJobFilterDto recurringCronJobFilterDto)
    {
        var filter = recurringCronJobFilterDto ?? new RecurringCronJobFilterDto();
        var query = this._recurringCronJobRepository.AsNoTracking();

        query = new RecurringCronJobFilter(query, filter).FilteredQuery();
        query = new RecurringCronJobListOrder(query, filter).OrderByQuery();
        using var connection = JobStorage.Current.GetConnection();
        var recurringJobs = connection.GetRecurringJobs();
        var data = query.Select(s => new RecurringCronJobListDto()
        {
            Id = s.Id,
            RecurringCronJobTitle = s.RecurringCronJobTitle,
            Description = s.Description,
            CreatedBy = s.CreatedBy.Name,
            IsActive = s.IsActive,
            IsManualInvokeAllowed = s.IsManualInvokeAllowed,
            CreatedAt = s.CreatedAt,
            HangfireId = s.HangfireId
        });

        var result = await new Result().SetPagingAsync(filter, data.Count());
        List<RecurringCronJobListDto> resultData = await data.ToPaged(result.Paging.Page, result.Paging.Size).ToListAsync();
        foreach (var item in resultData)
        {
            item.LastExecution = recurringJobs.FirstOrDefault(m => m.Id == item.HangfireId)?.LastExecution;
            item.NextExecution = recurringJobs.FirstOrDefault(m => m.Id == item.HangfireId)?.NextExecution;
        }
        result.Data = resultData;
        return result;
    }

    public async Task<Result> UpdateCronJobAsync(RecurringCronJobEditDto recurringCronJobEditDto)
    {
        Result result = new();
        RecurringCronJob entity = await _recurringCronJobRepository.AsNoTracking().FirstOrDefaultAsync(s => s.Id == recurringCronJobEditDto.Id);
        entity.IsActive = recurringCronJobEditDto.IsActive;
        entity.UpdatedAt = DateTime.Now;
        await _recurringCronJobRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        if (recurringCronJobEditDto.IsActive)
        {
            if (string.Equals(entity.HangfireId, HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
            {
                var generalSettings = await _generalSettingsRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Key == HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_KEY);

                var intervalInHours = generalSettings?.Value != null
                    ? int.Parse(generalSettings.Value)
                    : HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

                var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

                CreateHangfireJob(entity.HangfireId, cronExpression);
            }
            else if (string.Equals(entity.HangfireId, HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
            {
                var generalSettings = await _generalSettingsRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Key == HangfireJobConstants.FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_KEY);

                var intervalInHours = generalSettings?.Value != null
                    ? int.Parse(generalSettings.Value)
                    : HangfireJobConstants.FETCH_SKU_BINRACK_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

                var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

                CreateHangfireJob(entity.HangfireId, cronExpression);
            }
            else if (string.Equals(entity.HangfireId, HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE, StringComparison.OrdinalIgnoreCase))
            {
                var generalSettings = await _generalSettingsRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Key == HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_INTERVAL_IN_HOURS_KEY);

                var intervalInHours = generalSettings?.Value != null
                    ? int.Parse(generalSettings.Value)
                    : HangfireJobConstants.START_IMAGE_ENHANCEMENT_MIN_PERCENT_INTERVAL_IN_HOURS_DEFAULT_VALUE;

                var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

                CreateHangfireJob(entity.HangfireId, cronExpression);
            }
            else if (string.Equals(entity.HangfireId, HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE, StringComparison.OrdinalIgnoreCase))
            {
                var generalSettings = await _generalSettingsRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Key == HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_KEY);

                var intervalInHours = generalSettings?.Value != null
                    ? int.Parse(generalSettings.Value)
                    : HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

                var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

                CreateHangfireJob(entity.HangfireId, cronExpression);
            }
            else if (string.Equals(entity.HangfireId, HangfireJobConstants.HELLO_WORLD_JOB_CODE, StringComparison.OrdinalIgnoreCase))
            {
                var generalSettings = await _generalSettingsRepository
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Key == HangfireJobConstants.HELLO_WORLD_JOB_INTERVAL_IN_HOURS_KEY);

                var intervalInHours = generalSettings?.Value != null
                    ? int.Parse(generalSettings.Value)
                    : HangfireJobConstants.HELLO_WORLD_JOB_INTERVAL_IN_HOURS_DEFAULT_VALUE;

                var cronExpression = intervalInHours.GetCronExpressionForEveryHours();

                CreateHangfireJob(entity.HangfireId, cronExpression);
            }
            else
            {
                CreateHangfireJob(entity.HangfireId);
            }
        }
        else
        {
            DeleteHangfireJobIfExists(entity.HangfireId);
        }
        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);
        return result;
    }

    public async Task<Result> RunNowAsync(RecurringCronJobRunNowDto recurringCronJobRunNowDto)
    {
        var recurringJob = await _recurringCronJobRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.HangfireId == recurringCronJobRunNowDto.HangfireId);

        Result result = new();

        if (recurringJob is null)
        {
            await result.SetErrorAsync(Messages.RecordNotFound);
            return result;
        }

        if (!recurringJob.IsActive)
        {
            await result.SetErrorAsync(Messages.RecurringJobIsNotActive);
            return result;
        }

        if (!recurringJob.IsManualInvokeAllowed)
        {
            await result.SetErrorAsync(Messages.RecurringJobDoesNotSupportManualInvoke);
            return result;
        }

        RecurringJob.TriggerJob(recurringCronJobRunNowDto.HangfireId);

        await result.SetSuccessAsync(Messages.RecurringJobInvokedSuccess);
        return result;
    }

    private static void DeleteHangfireJobIfExists(string jobName)
    {
        RecurringJob.RemoveIfExists(jobName);
    }

    private void CreateHangfireJob(string jobName, string cronExpression = null)
    {
        var options = new RecurringJobOptions
        {
            TimeZone = TimeZoneInfo.Utc
        };

        if (jobName.ToUpper() == "FETCHDATAFROMSTUDIOFORM")
        {
            RecurringJob.AddOrUpdate("FetchDataFromStudioForm",
                () => _databaseFormService.FetchDataFromStudio(null), Cron.Daily(1, 0),
                options);
        }
        else if (jobName.ToUpper() == "ASSIGNALLDATABASEFORMIMAGES")
        {
            RecurringJob.AddOrUpdate("AssignAllDatabaseFormImages",
                () => _databaseFormService.AssignAllDatabaseFormImages(null), Cron.HourInterval(3),
                options);
        }
        else if (jobName.ToUpper() == "CHANNELDOWNLOADLISTING")
        {
            RecurringJob.AddOrUpdate("ChannelDownloadListing",
                () => _syncChannelService.SyncChannelDownloadListing(), Cron.Daily(23, 15),
                options);
        }
        else if (jobName.ToUpper() == "CHANNELLINKEDSKU")
        {
            RecurringJob.AddOrUpdate("ChannelLinkedSKU",
                () => _syncChannelService.SyncChannelLinkedSKU(), Cron.Daily(23, 45),
                options);
        }
        else if (jobName.ToUpper() == "LINNWORKSPRICESOLDSYNC")
        {
            RecurringJob.AddOrUpdate("LinnworksPriceSoldSync",
                () => _priceSoldSyncService.SyncPriceSold(), Cron.Monthly(2, 0),
                options);
        }
        else if (jobName.ToUpper() == "LINNWORKSPRICERETAILSYNC")
        {
            RecurringJob.AddOrUpdate("LinnworksPriceRetailSync",
                () => _priceSoldSyncService.SyncPriceRetail(), Cron.Monthly(2, 0),
                options);
        }
        else if (jobName.ToUpper() == "ARCHIVEDDATABASEFORMPERMANENTDELETE")
        {
            RecurringJob.AddOrUpdate("ArchivedDatabaseFormPermanentDelete",
                () => _syncArchivedDatabaseFormService.ArchivedDatabaseFormPermanentDelete(), Cron.Daily(23, 30),
                options);
        }
        else if (jobName.ToUpper() == "EBAYENDLISTINGANDRELISTING")
        {
            RecurringJob.AddOrUpdate("EbayEndListingAndReListing",
                () => _ebaySyncService.EbayEndListingAndReListing(), Cron.MinuteInterval(30),
                options);
        }
        else if (jobName.ToUpper() == "GETIMPORTCONFIGURATION")
        {
            RecurringJob.AddOrUpdate("GetImportConfiguration",
                () => _importConfigurationService.GetImportConfiguration(), Cron.Daily(02, 00),
                options);
        }
        else if (jobName.ToUpper() == "SHOPIFYLISTING")
        {
            RecurringJob.AddOrUpdate("ShopifyListing",
                () => _syncShopifylistingService.CreateShopifylisting(), Cron.MinuteInterval(30),
                options);
        }
        else if (jobName.ToUpper() == "ARCHIVEDSTUDIOFORMPERMANENTDELETE")
        {
            RecurringJob.AddOrUpdate("ArchivedStudioFormPermanentDelete",
                () => _syncArchivedStudioFormService.ArchivedStudioFormPermanentDelete(), Cron.Daily(23, 30),
                options);
        }
        else if (jobName.ToUpper() == "EBAYLISTING")
        {
            RecurringJob.AddOrUpdate("EbayListing",
                () => _syncShopifylistingService.CreateEbaylisting(), Cron.Hourly,
                options);
        }
        else if (jobName.ToUpper() == "REMOVEALLSTUDIOBACKGROUDIMAGE")
        {
            RecurringJob.AddOrUpdate("RemoveAllStudioBackgroudImage",
                () => _databaseFormService.RemoveAllBackGroundImages(), Cron.MinuteInterval(30),
                options);
        }
        else if (jobName.ToUpper() == "PROGRESSASYNC")
        {
            RecurringJob.AddOrUpdate("ProgressAsync",
                () => _databaseFormService.ProgressAsync(), Cron.Daily(01, 30),
                options);
        }
        else if (jobName.ToUpper() == "SYNCALLEBAYTEMPLATE")
        {
            RecurringJob.AddOrUpdate("SyncAllEBayTemplate",
                () => _ebaySyncService.SyncAllEBayTemplate(1, string.Empty, null), Cron.Daily(0, 1),
                options);
        }
        else if (jobName.ToUpper() == "SYNCEBAYTEMPLATES")
        {
            RecurringJob.AddOrUpdate("SyncEBayTemplates",
                () => _ebaySyncService.SyncEBayTemplates(null), Cron.Daily(0, 1),
                options);
        }
        else if (jobName.ToUpper() == "SYNCALLARCHIVEDPRODUCTS")
        {
            RecurringJob.AddOrUpdate("SyncAllArchivedProducts",
                () => _ebaySyncService.SyncAllArchivedProducts(1, null), Cron.Daily(0, 30),
                options);
        }
        else if (jobName.ToUpper() == "SYNCARCHIVEDPRODUCTS")
        {
            RecurringJob.AddOrUpdate("SyncArchivedProducts",
                () => _ebaySyncService.SyncArchivedProduct(null), Cron.Daily(0, 30),
                options);
        }
        else if (jobName.ToUpper() == "EBAYENDANDRELISTINGPRODUCT")
        {
            RecurringJob.AddOrUpdate("EbayEndAndReListingProduct",
                () => _ebaySyncService.EbayEndAndReListingProduct(null), Cron.Hourly(1),
                options);
        }
        else if (jobName.ToUpper() == "SYNCDELETEEBAYTEMPLATE")
        {
            RecurringJob.AddOrUpdate("SyncDeleteEbayTemplate",
                () => _ebaySyncService.SyncDeleteEbayTemplate(null), Cron.MinuteInterval(15),
                options);
        }
        else if (jobName.ToUpper() == "SYNCEXTENDEDPROPERTY")
        {
            RecurringJob.AddOrUpdate("SyncExtendedProperty",
                () => _syncExtendedPropertiesService.SyncData(null), Cron.Weekly(DayOfWeek.Saturday, 1),
                options);
        }
        else if (jobName.ToUpper() == "STOREPRICEDISCOUNTERLINNWORKANDEBAYFILE")
        {
            //every sunday 6:00 AM
            RecurringJob.AddOrUpdate("StorePriceDiscounterLinnWorkAndEbayFile",
                () => _pricingDiscounterService.StoreLinnWorkAndEbayFile(null), "0 6 * * 0",
                options);
        }
        else if (jobName.ToUpper() == "STORESHOPIFYPRICEDISCOUNTERLINNWORKANDSHOPIFYFILE")
        {
            //every sunday 6:00 AM
            RecurringJob.AddOrUpdate("StoreShopifyPriceDiscounterLinnWorkAndShopifyFile",
                () => _shopifyPricingDiscounterService.StoreLinnWorkAndShopifFile(), "0 6 * * 0",
                options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.IMPORT_SKU_TO_LINNWORK_JOB_CODE,
                    () => _skuImportService.ImportAllScheduledSku(),
                    cronExpression,
                    options);
        }
        else if (jobName.ToUpper() == "AISTETICSYNC")
        {
            // If cron expression is present use it for every given hours else use default cron expression of every day 8:00 PM
            RecurringJob
                .AddOrUpdate(
                    "AiSteticSync",
                    () => _databaseFormService.UpdateAIstetic(),
                    Cron.MinuteInterval(2),
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.FETCH_SKU_READY_TO_LIST_JOB_CODE,
                    () => _fetchSkuReadyToListService.FetchSkuReadyToList(),
                    cronExpression,
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.FETCH_SKU_BINRACK_JOB_CODE,
                    () => _fetchSkuBinRackService.FetchSkuBinRacks(),
                    cronExpression,
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.HELLO_WORLD_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.HELLO_WORLD_JOB_CODE,
                    () => _helloWorldService.RunHelloWorld(),
                    cronExpression,
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.SHOPIFY_PRODUCT_TAGGING_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.SHOPIFY_PRODUCT_TAGGING_JOB_CODE,
                    () => _shopifyProductReportService.AddShopfifyTaggingProcessInQueue(),
                    Cron.Hourly(1),
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.SHOPIFY_PRODUCT_REPORT_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.SHOPIFY_PRODUCT_REPORT_JOB_CODE,
                    () => _shopifyProductReportService.AddShopifyReportProcessInQueue(),
                    Cron.Daily(1, 1),
                    options);
        }
        else if (string.Equals(jobName, HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE, StringComparison.OrdinalIgnoreCase))
        {
            RecurringJob
                .AddOrUpdate(
                    HangfireJobConstants.START_IMAGE_ENHANCEMENT_JOB_CODE,
                    () => _imageEnhancementService.StartImageEnhancementProcess(null),
                    cronExpression,
                    options);
        }
    }
}
