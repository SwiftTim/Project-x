using System.Security.Claims;
using NCBABudget.API.Data;
using NCBABudget.API.Models;

namespace NCBABudget.API.Middleware;

public class AuditMiddleware
{
    private readonly RequestDelegate _next;

    public AuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? string.Empty;

        // Only log mutating requests that modify budget data
        if ((method == "POST" || method == "PUT" || method == "DELETE" || method == "PATCH") &&
            path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? context.User.FindFirst("oid")?.Value
                         ?? "System";
            var userName = context.User.FindFirst(ClaimTypes.Name)?.Value
                          ?? context.User.FindFirst("name")?.Value
                          ?? "System User";

            var segments = path.Trim('/').Split('/');
            var entityType = segments.Length > 1 ? segments[1] : "Unknown";
            var entityId = segments.Length > 2 ? segments[2] : string.Empty;

            var audit = new AuditLog
            {
                EntityType = entityType,
                EntityId = entityId,
                Action = $"{method} {path}",
                UserId = userId,
                UserName = userName,
                Timestamp = DateTime.UtcNow,
                IpAddress = context.Connection.RemoteIpAddress?.ToString()
            };

            dbContext.AuditLogs.Add(audit);
            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch
            {
                // Never let audit logging fail the primary request
            }
        }

        await _next(context);
    }
}
