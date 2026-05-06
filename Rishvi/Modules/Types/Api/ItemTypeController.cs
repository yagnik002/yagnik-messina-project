using Rishvi.Modules.Types.Data.Permissions;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Services;

namespace Rishvi.Modules.Types.Api;

/// <summary>
/// Controller for managing item types.
/// </summary>
[Route("api/item-types")]
public class ItemTypeController : BaseController
{
    private readonly IItemTypeService _itemTypeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ItemTypeController"/> class.
    /// </summary>
    /// <param name="itemTypeService">The item type service.</param>
    public ItemTypeController(
        IItemTypeService itemTypeService)
    {
        _itemTypeService = itemTypeService;
    }

    /// <summary>
    /// Gets a list of item types based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of item types.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.List])]
    public async Task<IActionResult> Get([FromQuery] ItemTypeFilterDto dto)
    {
        return Result(await _itemTypeService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets an item type by its ID.
    /// </summary>
    /// <param name="id">The ID of the item type.</param>
    /// <returns>The item type with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _itemTypeService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new item type.
    /// </summary>
    /// <param name="dto">The item type data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.Create])]
    public async Task<IActionResult> Post([FromBody] ItemTypeCreateDto dto)
    {
        return Result(await _itemTypeService.CreateAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Updates an existing item type.
    /// </summary>
    /// <param name="dto">The item type data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ItemTypeEditDto dto)
    {
        return Result(await _itemTypeService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes item types based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the item types to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _itemTypeService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edits and deletes an item type based on the provided IDs.
    /// </summary>
    /// <param name="id">The ID of the item type to edit.</param>
    /// <param name="deleteId">The ID of the item type to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-item")]
    [AuthorizeApiAdminUser(permissions: [ItemTypePermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _itemTypeService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets all active items by category and eBay category.
    /// </summary>
    /// <param name="dto">The data transfer object containing category and eBay category information.</param>
    /// <returns>A list of all active items by category and eBay category.</returns>
    [HttpPost, Route("get-all-active-item-by-category-and-ebay-category")]
    public async Task<IActionResult> GetAllActiveItemByCategoryAndEbayCategory([FromBody] GetItemTypeDto dto)
    {
        return Result(await _itemTypeService.GetAllActiveItemByCategoryAndEbayCategory(dto));
    }
}
