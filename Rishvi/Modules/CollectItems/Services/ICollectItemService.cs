using Rishvi.Modules.CollectItems.Models.DTOs;

namespace Rishvi.Modules.CollectItems.Services;

/// <summary>
/// Represents a service for CollectItem entities.
/// </summary>
public interface ICollectItemService
{
    Task<Result> ListAsync(
        CollectItemFilterDto dto,
        IHeaderDictionary header);

    Task<Result> MoveToCollectAsync(
        MoveToCollectItemDto dto,
        IHeaderDictionary header);

    Task<Result> MoveToCollectedAsync(
        MoveToCollectedItemDto dto,
        IHeaderDictionary header);

    Task<Result> RecoverFromCollectAsync(
        RecoverFromCollectItemDto dto,
        IHeaderDictionary header);
}
