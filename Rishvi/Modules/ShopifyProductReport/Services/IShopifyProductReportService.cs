using Rishvi.Modules.ShopifyProductReport.Models.DTOs;

namespace Rishvi.Modules.ShopifyProductReport.Services;

/// <summary>
/// Service for managing Shopify product report operations.
/// </summary>
public interface IShopifyProductReportService
{
    /// <summary>
    /// Adds Shopify tagging process to the queue.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="Result"/> object.</returns>
    Task<Result> AddShopfifyTaggingProcessInQueue();

    Task<Result> AddShopifyReportProcessInQueue();

    /// <summary>
    /// Lists the Shopify process data based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <param name="headers">The request headers.</param>
    /// <returns>A filtered list of Shopify process data.</returns>
    Task<Result> ListAsync(ShopifyProcessDataFilterDto dto, IHeaderDictionary headers);

    /// <summary>
    /// Lists the Shopify process queue based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <param name="headers">The request headers.</param>
    /// <returns>A filtered list of Shopify process queue.</returns>
    Task<Result> ListQueueAsync(ShopifyProcessQueueFilterDto dto, IHeaderDictionary headers);
} 
