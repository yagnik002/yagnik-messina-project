using System.Text.Json;

using Rishvi.Modules.GeneralSetting.Models;
using Rishvi.Modules.ShopifyProductReport.Models;
using Rishvi.Modules.ShopifyProductReport.Models.DTOs;
using Rishvi.Modules.ShopifyProductReport.Filters;

namespace Rishvi.Modules.ShopifyProductReport.Services;

/// <summary>
/// Service for managing Shopify product report operations.
/// </summary>
public class ShopifyProductReportService : IShopifyProductReportService
{
    private readonly IRepository<ShopifyProductTaggingRule> _shopifyProductTaggingRuleRepository;
    private readonly IRepository<ShopifyProcessQueue> _shopifyProcessQueueRepository;
    private readonly IRepository<ShopifyProcessData> _shopifyProcessDataRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AwsSettings _awsSettings;
    private readonly ShopifySettings _shopifySettings;
    private readonly IRepository<GeneralSettings> _generalSettingsRepository;

    public ShopifyProductReportService(
        IRepository<ShopifyProductTaggingRule> shopifyProductTaggingRuleRepository,
        IRepository<ShopifyProcessQueue> shopifyProcessQueueRepository,
        IRepository<ShopifyProcessData> shopifyProcessDataRepository,
        IUnitOfWork unitOfWork,
        IOptions<AwsSettings> awsSettings,
        IOptions<ShopifySettings> shopifySettings,
        IRepository<GeneralSettings> generalSettingsRepository)
    {
        _shopifyProductTaggingRuleRepository = shopifyProductTaggingRuleRepository;
        _shopifyProcessQueueRepository = shopifyProcessQueueRepository;
        _shopifyProcessDataRepository = shopifyProcessDataRepository;
        _unitOfWork = unitOfWork;
        _awsSettings = awsSettings.Value;
        _shopifySettings = shopifySettings.Value;
        _generalSettingsRepository = generalSettingsRepository;
    }

    /// <summary>
    /// Adds Shopify tagging process to the queue.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="Result"/> object.</returns>
    public async Task<Result> AddShopfifyTaggingProcessInQueue()
    {
        try
        {
            var shouldUpdateTaggingData = this._generalSettingsRepository.Get(m => m.Key == "SHOULD_UPDATE_SHPOFIY_TAGGING_DATA").ToList();

            // Retrieve all records from ShopifyProductTaggingRules table
            var taggingRules = await _shopifyProductTaggingRuleRepository
                .AsNoTracking()
                .ToListAsync();

            if (!taggingRules.Any())
            {
                return new Result()
                    .SetError("No Shopify product tagging rules found.");
            }

            var currentDate = DateTime.Now;
            var queueRecord = new ShopifyProcessQueue
            {
                Id = Guid.NewGuid(),
                TaskType = "ShopifyTagging",
                TaskStatus = "Pending",
                Priority = 1,
                RetryCount = 0,
                TaskData = System.Text.Json.JsonSerializer.Serialize(new ShopifyProductTaggingTaskData()
                {
                    ShopifyTaggingRules = taggingRules,
                    S3Config = new S3Config()
                    {
                        AwsAccessKey = _awsSettings.AwsAccessKey,
                        AwsBucketName = _awsSettings.AwsBucketName,
                        AwsSecretKey = _awsSettings.AwsSecretKey
                    },
                    ShopifyConfig = new ShopifyConfig()
                    {
                        AccessToken = _shopifySettings.AdminToken,
                        StoreUrl = _shopifySettings.Domain
                    },
                    ShouldUpdateData = shouldUpdateTaggingData?.Count() > 0 == true && shouldUpdateTaggingData.FirstOrDefault().Value?.ToUpper() == "YES",
                    StartDate = DateTime.UtcNow.AddHours(-1),
                    EndDate = DateTime.UtcNow
                }),
                ErrorMessage = null,
                CreatedAt = currentDate,
                UpdatedAt = currentDate
            };

            _shopifyProcessQueueRepository.Add(queueRecord);

            // Commit the changes
            _unitOfWork.Commit();

            return new Result()
                .SetSuccess($"Successfully added data into Shopify tagging processes to the queue.");
        }
        catch (Exception ex)
        {
            return new Result()
                .SetError($"Error adding Shopify tagging processes to queue: {ex.Message}");
        }
    }

    public async Task<Result> AddShopifyReportProcessInQueue()
    {
        try
        {
            var shouldUpdateTaggingData = this._generalSettingsRepository.Get(m => m.Key == "SHOULD_UPDATE_SHPOFIY_TAGGING_DATA").ToList();

            var currentDate = DateTime.Now;
            var queueRecord = new ShopifyProcessQueue
            {
                Id = Guid.NewGuid(),
                TaskType = "ShopifyReport",
                TaskStatus = "Pending",
                Priority = 1,
                RetryCount = 0,
                TaskData = System.Text.Json.JsonSerializer.Serialize(new ShopifyProductReportTaskData()
                {
                    CreatedAfterForMissingImage = DateTime.UtcNow.AddDays(-1),
                    S3Config = new S3Config()
                    {
                        AwsAccessKey = _awsSettings.AwsAccessKey,
                        AwsBucketName = _awsSettings.AwsBucketName,
                        AwsSecretKey = _awsSettings.AwsSecretKey
                    },
                    ShopifyConfig = new ShopifyConfig()
                    {
                        AccessToken = _shopifySettings.AdminToken,
                        StoreUrl = _shopifySettings.Domain
                    },
                    ShouldUpdateData = shouldUpdateTaggingData?.Count() > 0 == true && shouldUpdateTaggingData.FirstOrDefault().Value?.ToUpper() == "YES",
                    OutOfStockStartDate = DateTime.UtcNow.AddDays(-90),
                    OutOfStockEndEndDate = DateTime.UtcNow,
                    DuplicateSkuCheckStartDate = DateTime.UtcNow.AddDays(-7),
                    DuplicateSkuCheckEndDate = DateTime.UtcNow
                }),
                ErrorMessage = null,
                CreatedAt = currentDate,
                UpdatedAt = currentDate
            };
            _shopifyProcessQueueRepository.Add(queueRecord);
            await _unitOfWork.CommitAsync();
            return new Result()
                .SetSuccess($"Successfully added Shopify report process to the queue.");
        }
        catch (Exception ex)
        {
            return new Result()
                .SetError($"Error adding Shopify report process to queue: {ex.Message}");
        }
    }

    /// <summary>
    /// Lists the Shopify process data based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <param name="headers">The request headers.</param>
    /// <returns>A filtered list of Shopify process data.</returns>
    public async Task<Result> ListAsync(ShopifyProcessDataFilterDto dto, IHeaderDictionary headers)
    {
        var filter = dto ?? new ShopifyProcessDataFilterDto();

        var query = _shopifyProcessDataRepository
            .AsNoTracking()
            ;

        query = new ShopifyProcessDataFilter(query, filter).FilteredQuery();
        query = new ShopifyProcessDataListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .Select(t => new ShopifyProcessDataListDto
            {
                Id = t.Id,
                ProcessDataFilePath = t.ProcessDataFilePath,
                ProcessType = t.ProcessType,
                TotalProcessedRecords = t.TotalProcessedRecords,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                ShopifyProcessQueueId = t.ShopifyProcessQueueId,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Lists the Shopify process queue based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <param name="headers">The request headers.</param>
    /// <returns>A filtered list of Shopify process queue.</returns>
    public async Task<Result> ListQueueAsync(ShopifyProcessQueueFilterDto dto, IHeaderDictionary headers)
    {
        var filter = dto ?? new ShopifyProcessQueueFilterDto();

        var query = _shopifyProcessQueueRepository
            .AsNoTracking();

        query = new ShopifyProcessQueueFilter(query, filter).FilteredQuery();
        query = new ShopifyProcessQueueListOrder(query, filter).OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .Select(t => new ShopifyProcessQueueListDto
            {
                Id = t.Id,
                TaskType = t.TaskType,
                TaskStatus = t.TaskStatus,
                Priority = t.Priority,
                RetryCount = t.RetryCount,
                TaskData = t.TaskData,
                ErrorMessage = t.ErrorMessage,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToList();

        return await Task.FromResult(result);
    }
}
