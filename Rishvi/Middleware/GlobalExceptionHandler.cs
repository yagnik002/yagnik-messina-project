using Microsoft.AspNetCore.Diagnostics;

namespace Rishvi.Middleware;

/// <summary>
/// Globally handles the exceptions
/// </summary>
/// <param name="logger"></param>
public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) 
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception, 
        CancellationToken cancellationToken)
    {
        // Log the exception
        logger
            .LogError(
                exception, "Something went wrong. Exception: {ExceptionMessage}",
                exception.Message);
        
        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        
        var response = await new Result()
            .SetErrorAsync(exception.Message);
        
        var json = JsonConvert.SerializeObject(response);

        await httpContext.Response.WriteAsync(json, cancellationToken);

        return true;
    }
}
