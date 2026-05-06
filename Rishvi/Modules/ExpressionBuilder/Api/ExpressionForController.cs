using Rishvi.Modules.ExpressionBuilder.Data.Permissions;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for managing expressions.
/// </summary>
[Route("api/expression-for")]
public class ExpressionForController : BaseController
{
    private readonly IExpressionForAdminService _expressionForAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForController"/> class.
    /// </summary>
    /// <param name="expressionForAdminService">The expression for admin service.</param>
    public ExpressionForController(
        IExpressionForAdminService expressionForAdminService)
    {
        _expressionForAdminService = expressionForAdminService;
    }

    /// <summary>
    /// Gets a list of expressions based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of expressions.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ExpressionForFilterDto dto)
    {
        return Result(await _expressionForAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets an expression by its ID.
    /// </summary>
    /// <param name="id">The ID of the expression.</param>
    /// <returns>The expression with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _expressionForAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new expression.
    /// </summary>
    /// <param name="dto">The expression data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ExpressionForCreateDto dto)
    {
        return Result(await _expressionForAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing expression.
    /// </summary>
    /// <param name="dto">The expression data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ExpressionForEditDto dto)
    {
        return Result(await _expressionForAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes expressions based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the expressions to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _expressionForAdminService.DeleteAsync(dto));
    }

    

    /// <summary>
    /// Gets the dropdown data for expressions.
    /// </summary>
    /// <returns>The dropdown data for expressions.</returns>
    [HttpGet, Route("get-expression-for")]
    public async Task<IActionResult> GetExpressionForDropdown()
    {
        return Result(await _expressionForAdminService.GetExpressionForDropdown());
    }

    /// <summary>
    /// Edit Delete Expression
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deleteId"></param>
    /// <returns></returns>
    [HttpPost, Route("edit-delete-expression")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> EditDelete(Guid id, Guid deleteId)
    {
        return Result(await _expressionForAdminService.EditDeleteAsync(id, deleteId));
    }
}
