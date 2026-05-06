using Rishvi.Modules.ExpressionBuilder.Data.Permissions;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for managing expressions for applicable fields.
/// </summary>
[Route("api/expression-for-applicable-field")]
public class ExpressionForApplicableFieldController : BaseController
{
    private readonly IExpressionForApplicableFieldAdminService _expressionForApplicableFieldAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionForApplicableFieldController"/> class.
    /// </summary>
    /// <param name="expressionForApplicableFieldAdminService">The expression for applicable field admin service.</param>
    public ExpressionForApplicableFieldController(
        IExpressionForApplicableFieldAdminService expressionForApplicableFieldAdminService)
    {
        _expressionForApplicableFieldAdminService = expressionForApplicableFieldAdminService;
    }

    /// <summary>
    /// Gets a list of expressions for applicable fields based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of expressions for applicable fields.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ExpressionForApplicableFieldFilterDto dto)
    {
        return Result(await _expressionForApplicableFieldAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }
    
    /// <summary>
    /// Gets an expression for an applicable field by its ID.
    /// </summary>
    /// <param name="id">The ID of the expression for applicable field.</param>
    /// <returns>The expression for applicable field with the specified ID.</returns>
    [HttpGet("{id:Guid}")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Edit])]
    public async Task<IActionResult> Get(Guid id)
    {
        return Result(await _expressionForApplicableFieldAdminService.ByIdAsync(id));
    }

    /// <summary>
    /// Creates a new expression for an applicable field.
    /// </summary>
    /// <param name="dto">The expression for applicable field data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ExpressionForApplicableFieldCreateDto dto)
    {
        return Result(await _expressionForApplicableFieldAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Updates an existing expression for an applicable field.
    /// </summary>
    /// <param name="dto">The expression for applicable field data transfer object.</param>
    /// <returns>The result of the update operation.</returns>
    [HttpPut("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Edit])]
    public async Task<IActionResult> Put([FromBody] ExpressionForApplicableFieldEditDto dto)
    {
        return Result(await _expressionForApplicableFieldAdminService.EditAsync(dto));
    }

    /// <summary>
    /// Deletes expressions for applicable fields based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the expressions for applicable fields to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _expressionForApplicableFieldAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Edit Delete Expression For Applicable Field
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deleteId"></param>
    /// <returns></returns>
    [HttpPost, Route("edit-delete-expressionFor-applicable-field")]
    [AuthorizeApiAdminUser()]
    public async Task<IActionResult> EditDelete(Guid id, Guid deleteId)
    {
        return Result(await _expressionForApplicableFieldAdminService.EditDeleteAsync(id, deleteId));
    }

    /// <summary>
    /// Gets expressions for applicable fields for a dropdown.
    /// </summary>
    /// <returns>A list of expressions for applicable fields for a dropdown.</returns>
    [HttpGet, Route("get-expression-for-applicable-field")]
    public async Task<IActionResult> GetExpressionForApplicableFieldForDropdown()
    {
        return Result(await _expressionForApplicableFieldAdminService.GetExpressionForApplicableFieldForDropdown());
    }

    /// <summary>
    /// Gets all table names.
    /// </summary>
    /// <returns>A list of all table names.</returns>
    [HttpGet, Route("get-all-tables")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Create])]
    public async Task<IActionResult> GetAllTableNames()
    {
        return Result(await _expressionForApplicableFieldAdminService.GetAllTableNames());
    }

    /// <summary>
    /// Gets all column names by table name.
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <returns>A list of all column names for the specified table.</returns>
    [HttpGet, Route("get-all-Columns-by-table/{tableName}")]
    [AuthorizeApiAdminUser(permissions: [ExpressionForApplicableFieldPermission.Create])]
    public async Task<IActionResult> GetAllColumnNamesByTable(string tableName)
    {
        return Result(await _expressionForApplicableFieldAdminService.GetAllColumnNamesByTable(tableName));
    }
}
