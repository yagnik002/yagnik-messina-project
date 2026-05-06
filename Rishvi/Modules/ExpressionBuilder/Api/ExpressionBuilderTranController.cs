using Rishvi.Modules.ExpressionBuilder.Data.Permissions;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Services;

namespace Rishvi.Modules.ExpressionBuilder.Api;

/// <summary>
/// Controller for managing expression builder transactions.
/// </summary>
[Route("api/expression-Builder-Tran")]
public class ExpressionBuilderTranController : BaseController
{
    private readonly IExpressionBuilderTranAdminService _expressionBuilderTranAdminService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionBuilderTranController"/> class.
    /// </summary>
    /// <param name="expressionBuilderTranAdminService">The expression builder transaction admin service.</param>
    public ExpressionBuilderTranController(IExpressionBuilderTranAdminService expressionBuilderTranAdminService)
    {
        _expressionBuilderTranAdminService = expressionBuilderTranAdminService;
    }

    /// <summary>
    /// Gets a list of expression builder transactions based on the provided filter.
    /// </summary>
    /// <param name="dto">The filter criteria.</param>
    /// <returns>A filtered list of expression builder transactions.</returns>
    [HttpGet("")]
    [AuthorizeApiAdminUser(permissions: [ExpressionBuilderTranPermission.List])]
    public async Task<IActionResult> Get([FromQuery] ExpressionBuilderTranFilterDto dto)
    {
        return Result(await _expressionBuilderTranAdminService.ListAsync(dto, HttpContext.Request.Headers));
    }

    /// <summary>
    /// Deletes expression builder transactions based on the provided IDs.
    /// </summary>
    /// <param name="dto">The IDs of the expression builder transactions to delete.</param>
    /// <returns>The result of the delete operation.</returns>
    [HttpPost, Route("delete")]
    [AuthorizeApiAdminUser(permissions: [ExpressionBuilderTranPermission.Delete])]
    public async Task<IActionResult> Delete([FromBody] IdsDto dto)
    {
        return Result(await _expressionBuilderTranAdminService.DeleteAsync(dto));
    }
}
