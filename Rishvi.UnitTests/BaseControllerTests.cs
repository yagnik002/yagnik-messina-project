namespace Rishvi.UnitTests;

public abstract class BaseControllerTests
{
    protected readonly HttpContext _httpContext = new DefaultHttpContext();

    protected BaseControllerTests()
    {
        _httpContext.Request.Headers.Authorization = "Bearer Token";
    }
}
