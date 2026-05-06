namespace Rishvi.Middleware;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        // Log the request
        var request = context.Request;

        _logger.LogInformation(
            "Incoming Request: {Method} {Path}",
            request.Method, 
            request.Path);
        
        await _next(context);

        // Log the response
        _logger.LogInformation(
            "Outgoing Response: {Method} {Path}, Status: {StatusCode}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode);
    }
}