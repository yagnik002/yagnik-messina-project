using Rishvi.Modules.Types.Data.Permissions;
using Rishvi.Modules.Types.Models.DTOs;
using Rishvi.Modules.Types.Services;

namespace Rishvi.Modules.Types.Api;

/// <summary>
/// Controller for managing fabrics fits types.
/// </summary>
[Route("api/fabrics-fits-types")]
public class FabricsFitsTypeController : BaseController
{
    private readonly IFabricsFitsTypeService _fabricsFitsTypeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="FabricsFitsTypeController"/> class.
    /// </summary>
    /// <param name="fabricsFitsTypeService">The fabrics fits type service.</param>
    public FabricsFitsTypeController(
        IFabricsFitsTypeService fabricsFitsTypeService)
    {
        _fabricsFitsTypeService = fabricsFitsTypeService;
    }

    /// <summary>
    /// Gets a list of fabrics fits types based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of fabrics fits types.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.List])]
    public async Task<IActionResult> Get([FromQuery] FabricsFitsTypeFilterDto dto)
    {
        return Result(await _fabricsFitsTypeService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets a fabrics fits type by its ID.
    /// </summary>
    /// <param name="id">The ID of the fabrics fits type.</param>
    /// <returns>The fabrics fits type with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _fabricsFitsTypeService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new fabrics fits type.
    /// </summary>
    /// <param name="dto">The fabrics fits type data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.Create])]
    public async Task<IActionResult> Post([FromBody] FabricsFitsTypeCreateDto dto)
    {
        return Result(await _fabricsFitsTypeService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    

    /// <summary>
    /// Updates an existing fabrics fits type.
    /// </summary>
    /// <param name="dto">The fabrics fits type data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.Edit])]
    public async Task<IActionResult> Put([FromBody] FabricsFitsTypeEditDto dto)
    {
        return Result(await _fabricsFitsTypeService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes fabrics fits types based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the fabrics fits types to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _fabricsFitsTypeService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edits and deletes fabrics fits types based on the provided IDs.
    /// </summary>
    /// <param name="id">The ID of the fabrics fits type to edit.</param>
    /// <param name="deleteId">The ID of the fabrics fits type to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-fabrics")]
    [AuthorizeApiAdminUser(permissions: [FabricsFitsTypePermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _fabricsFitsTypeService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets all active fabrics fits types by category and eBay category.
    /// </summary>
    /// <param name="dto">The data transfer object containing category and eBay category information.</param>
    /// <returns>A list of all active fabrics fits types by category and eBay category.</returns>
    [HttpPost, Route("get-all-active-fabrics-fits-by-category-and-ebay-category")]
    public async Task<IActionResult> GetAllActiveFabricsFitsByCategoryAndEbayCategory([FromBody] GetFabricsFitsTypeDto dto)
    {
        return Result(await _fabricsFitsTypeService.GetAllActiveFabricsFitsByCategoryAndEbayCategory(dto));
    }
}
