namespace Rishvi.Modules.Core.Api;

/// <summary>
/// Base controller providing common functionality for API controllers.
/// </summary>
public class BaseController : ControllerBase
{
    /// <summary>
    /// Returns an IActionResult with the serialized entity in camel case format.
    /// </summary>
    /// <param name="entity">The entity to serialize and return.</param>
    /// <returns>NotFound if the entity is null, otherwise Ok with the serialized entity.</returns>
    protected IActionResult Result(dynamic entity)
    {
        return entity == null ? NotFound() : Ok(entity);
    }

    /// <summary>
    /// Returns an IActionResult with the original entity.
    /// </summary>
    /// <param name="entity">The entity to return.</param>
    /// <returns>NotFound if the entity is null, otherwise Ok with the entity.</returns>
    protected IActionResult OriginalResult(dynamic entity)
    {
        return entity == null ? NotFound() : Ok(entity);
    }
}
