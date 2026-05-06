using Rishvi.Modules.EbayCategories.Data.Permissions;
using Rishvi.Modules.EbayCategories.Models.DTOs;
using Rishvi.Modules.EbayCategories.Services;

namespace Rishvi.Modules.EbayCategories.Api;

/// <summary>
/// Controller for managing eBay categories.
/// </summary>
[Route("api/ebay-categories")]
public class EbayCategoriesAdminController : BaseController
{
    private readonly IEbayCategoryAdminService _ebayCategoryAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="EbayCategoriesAdminController"/> class.
    /// </summary>
    /// <param name="ebayCategoryAdminService">The eBay category admin service.</param>
    public EbayCategoriesAdminController(
        IEbayCategoryAdminService ebayCategoryAdminService)
    {
        _ebayCategoryAdminService = ebayCategoryAdminService;
    }

    /// <summary>
    /// Gets a list of eBay categories based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of eBay categories.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.List])]
    public async Task<IActionResult> Get([FromQuery] EbayCategoryFilterDto dto)
    {
        return Result(await _ebayCategoryAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets an eBay category by its ID.
    /// </summary>
    /// <param name="id">The ID of the eBay category.</param>
    /// <returns>The eBay category with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _ebayCategoryAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new eBay category.
    /// </summary>
    /// <param name="dto">The eBay category data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.Create])]
    public async Task<IActionResult> Post([FromBody] EbayCategoryCreateDto dto)
    {
        return Result(await _ebayCategoryAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing eBay category.
    /// </summary>
    /// <param name="dto">The eBay category data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] EbayCategoryEditDto dto)
    {
        return Result(await _ebayCategoryAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes eBay categories based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the eBay categories to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _ebayCategoryAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edits and deletes an eBay category.
    /// </summary>
    /// <param name="id">The ID of the eBay category to edit.</param>
    /// <param name="deleteId">The ID of the eBay category to delete.</param>
    /// <returns>The result of the edit and delete operation.</returns>
    [HttpPost, Route("edit-delete-ebay-cat")]
    [AuthorizeApiAdminUser(permissions: [EbayCategoryPermission.Delete])]
    public async Task<IActionResult> EditDeleteAsync(Guid id, Guid deleteId)
    {
        return Result(await _ebayCategoryAdminService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets all eBay categories of a specific category.
    /// </summary>
    /// <param name="id">The ID of the category.</param>
    /// <returns>A list of all eBay categories of the specified category.</returns>
    [HttpGet("get-all-ebay-category-of-category/{id:Guid}")]
    //[AuthorizeApiAdminUser(permissions: new[] { FeaturesTypePermission.List })]
    public async Task<IActionResult> GetAllEbayCategoryOfCategory(Guid id)
    {
        return Result(await _ebayCategoryAdminService.GetAllEbayCategoryOfCategoryAsync(id));
    }

    /// <summary>
    /// Gets eBay categories based on gender and category.
    /// </summary>
    /// <param name="genderId">The ID of the gender.</param>
    /// <param name="categoryId">The ID of the category.</param>
    /// <returns>A list of eBay categories based on gender and category.</returns>
    [HttpGet("get-ebay-category-from-gender-and-category/{genderId:Guid}/{categoryId:Guid}")]
    //[AuthorizeApiAdminUser(permissions: new[] { FeaturesTypePermission.List })]
    public async Task<IActionResult> GetEbayCategoryFromGenderAndCategory(Guid genderId, Guid categoryId)
    {
        return Result(await _ebayCategoryAdminService.GetEbayCategoryFromGenderAndCategory(categoryId, genderId));
    }

    /// <summary>
    /// Gets eBay and TikTok categories.
    /// </summary>
    /// <returns>A list of eBay and TikTok categories.</returns>
    [HttpGet("get-ebay-category-and-tiktok-category")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> GetEbaytiktokCategories()
    {
        return Result(await _ebayCategoryAdminService.GetEbaytiktokCategoriesAsync());
    }
}
