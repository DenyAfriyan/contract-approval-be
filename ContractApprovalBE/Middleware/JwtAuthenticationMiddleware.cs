using ContractApprovalBE.Services;

namespace ContractApprovalBE.Middleware;

public class JwtAuthenticationMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context, IJwtTokenService jwtTokenService)
    {
        if (!context.Request.Path.StartsWithSegments("/api/contracts") &&
            !context.Request.Path.StartsWithSegments("/api/audit-logs"))
        {
            await next(context);
            return;
        }

        var authorization = context.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorization) ||
            !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { message = "Missing bearer token." });
            return;
        }

        var token = authorization["Bearer ".Length..].Trim();
        var principal = jwtTokenService.ValidateToken(token);
        if (principal is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { message = "Invalid or expired token." });
            return;
        }

        context.User = principal;
        await next(context);
    }
}
