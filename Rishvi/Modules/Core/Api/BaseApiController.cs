namespace Rishvi.Modules.Core.Api;

/// <summary>
/// Base API controller providing common functionality for API controllers.
/// </summary>
public class BaseApiController : ControllerBase
{
   
    

    /// <summary>
    /// Initializes a new instance of the <see cref="BaseApiController"/> class.
    /// </summary>
    public BaseApiController()
    {

    }

    /// <summary>
    /// Returns an appropriate <see cref="ActionResult"/> based on the provided entity.
    /// </summary>
    /// <param name="entity">The entity to be returned in the response.</param>
    /// <returns>
    /// Returns <see cref="NotFound"/> if the entity is null, otherwise returns <see cref="Ok"/> with the entity.
    /// </returns>
    protected ActionResult Result(dynamic entity)
    {
        return entity == null ? NotFound() : (ActionResult)Ok(entity);
    }
}
