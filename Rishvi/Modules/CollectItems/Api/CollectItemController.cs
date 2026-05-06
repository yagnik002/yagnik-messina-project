using Rishvi.Modules.CollectItems.Data.Permissions;
using Rishvi.Modules.CollectItems.Models.DTOs;
using Rishvi.Modules.CollectItems.Services;

namespace Rishvi.Modules.CollectItems.Api;

/// <summary>
/// Controller for managing collect items.
/// </summary>
[Route("api/collect-items")]
public class CollectItemController : BaseController
{
    private readonly ICollectItemService _collectItemService;

    /// <summary>
    /// Initializes a new instance of the <see cref="CollectItemController"/> class.
    /// </summary>
    /// <param name="collectItemService">The collect item service.</param>
    public CollectItemController(
        ICollectItemService collectItemService)
    {
        _collectItemService = collectItemService;
    }

    /// <summary>
    /// Gets a list of collect items based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of collect items.</returns>
    [HttpGet]
    [AuthorizeApiAdminUser(permissions: [CollectItemPermission.List])]
    public async Task<IActionResult> Get(
        [FromQuery] CollectItemFilterDto dto)
    {
        return Result(
            await _collectItemService
                .ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Moves an item to the collect state.
    /// </summary>
    /// <param name="dto">The data transfer object containing item details.</param>
    /// <returns>The result of the move operation.</returns>
    [HttpPost("move-to-collect")]
    [AuthorizeApiAdminUser(permissions: [CollectItemPermission.Create])]
    public async Task<IActionResult> MoveToCollect(
        [FromBody] MoveToCollectItemDto dto)
    {
        return Result(
            await _collectItemService
                .MoveToCollectAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Moves an item to the collected state.
    /// </summary>
    /// <param name="dto">The data transfer object containing item details.</param>
    /// <returns>The result of the move operation.</returns>
    [HttpPost("move-to-collected")]
    [AuthorizeApiAdminUser(permissions: [CollectItemPermission.Edit])]
    public async Task<IActionResult> MoveToCollected(
        [FromBody] MoveToCollectedItemDto dto)
    {
        return Result(
            await _collectItemService
                .MoveToCollectedAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Recovers an item from the collect state.
    /// </summary>
    /// <param name="dto">The data transfer object containing item details.</param>
    /// <returns>The result of the recovery operation.</returns>
    [HttpPost("recover-from-collect")]
    [AuthorizeApiAdminUser(permissions: [CollectItemPermission.Edit])]
    public async Task<IActionResult> RecoverFromCollect(
        [FromBody] RecoverFromCollectItemDto dto)
    {
        return Result(
            await _collectItemService
                .RecoverFromCollectAsync(dto, HttpContext.Request.Headers));
    }
}
