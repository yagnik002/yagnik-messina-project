using Rishvi.Modules.DatabaseForms.Data.Permissions;
using Rishvi.Modules.ExpressionBuilder.Data.Permissions;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for managing expression builder operations.
/// </summary>
[Route("api/expression-Builder")]
public class ExpressionBuilderController : BaseController
{
    private readonly IExpressionBuilderAdminService _expressionBuilderAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderController"/> class.
    /// </summary>
    /// <param name="expressionBuilderAdminService">The expression builder admin service.</param>
    public ExpressionBuilderController(IExpressionBuilderAdminService expressionBuilderAdminService)
    {
        _expressionBuilderAdminService = expressionBuilderAdminService;
    }

    /// <summary>
    /// Gets a list of expression builders based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of expression builders.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionBuilderPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ExpressionBuilderFilterDto dto)
    {
        return Result(await _expressionBuilderAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Creates a new expression builder.
    /// </summary>
    /// <param name="dto">The expression builder data transfer object.</param>
    /// <returns>The result of the creation operation.</returns>
    [HttpPost, Route("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionBuilderPermission.Create])]
    public async Task<IActionResult> Post([FromBody] ExpressionBuilderCustomDto dto)
    {
        return Result(await _expressionBuilderAdminService.CreateAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes expression builders based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the expression builders to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ExpressionBuilderPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _expressionBuilderAdminService.DeleteAsync(dto));
    }

    /// <summary>
    /// Exports data for database form based on user ID, studio ID, and date.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="studioId">The studio ID.</param>
    /// <param name="date">The date.</param>
    /// <returns>The exported data for the database form.</returns>
    [HttpGet, Route("export-expression-Builder-for-databaseform/{userId:Guid}/{studioId:Guid}/{date}")]
    [AuthorizeApiAdminUser(permissions: [DatabaseFormPermission.Export])]
    public async Task<IActionResult> ExportDataForDatabaseForm(Guid userId, Guid studioId, string date)
    {
        return Result(await _expressionBuilderAdminService.ExportDataForDatabaseForm(userId, studioId, date, HttpContext.Request.Headers));
    }
}
