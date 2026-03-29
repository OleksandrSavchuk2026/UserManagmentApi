namespace UserManagementApi.Middleware;

/// <summary>
/// Middleware for token-based authentication.
/// Validates Bearer tokens in incoming requests.
/// Returns 401 Unauthorized for missing or invalid tokens.
/// </summary>
public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;
    private readonly HashSet<string> _validTokens;

    // Endpoints that don't require authentication
    private static readonly HashSet<string> ExcludedPaths = new()
    {
        "/swagger",
        "/openapi",
        "/health"
    };

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;

        // Initialize with sample valid tokens (in production, validate against a database or external service)
        _validTokens = new HashSet<string>
        {
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.test_token_1",
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.test_token_2",
            "valid_token_for_testing"
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";

        // Skip authentication for excluded paths
        if (ExcludedPaths.Any(excludedPath => path.Contains(excludedPath)))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].ToString();

        if (string.IsNullOrWhiteSpace(authHeader))
        {
            _logger.LogWarning("Authorization header missing in request to {Path}", path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "Authorization header is missing"
            });
            return;
        }

        if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Invalid Authorization header format in request to {Path}", path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "Authorization header must be in format: Bearer <token>"
            });
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (!IsValidToken(token))
        {
            _logger.LogWarning("Invalid token provided in request to {Path}", path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Unauthorized",
                message = "Invalid or expired token"
            });
            return;
        }

        _logger.LogInformation("Valid token authenticated for request to {Path}", path);
        await _next(context);
    }

    private bool IsValidToken(string token)
    {
        return _validTokens.Contains(token);
    }
}
