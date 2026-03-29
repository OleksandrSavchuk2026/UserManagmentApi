namespace UserManagementApi.Middleware;

/// <summary>
/// Middleware for logging HTTP requests and responses.
/// Records HTTP method, path, and response status code for auditing purposes.
/// </summary>
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestStartTime = DateTime.UtcNow;
        var method = context.Request.Method;
        var path = context.Request.Path;
        var queryString = context.Request.QueryString;

        // Log incoming request
        _logger.LogInformation("Incoming Request - Method: {Method}, Path: {Path}{QueryString}",
            method, path, queryString);

        try
        {
            await _next(context);

            var responseTime = DateTime.UtcNow - requestStartTime;
            var statusCode = context.Response.StatusCode;

            // Log outgoing response
            _logger.LogInformation("Outgoing Response - Method: {Method}, Path: {Path}, Status Code: {StatusCode}, Response Time: {ResponseTime}ms",
                method, path, statusCode, responseTime.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in logging middleware");
            throw;
        }
    }
}
