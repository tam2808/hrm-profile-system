using HRM.Profile.API.Data;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HRM.Profile.API.Middleware;

/// <summary>
/// Gán thông tin user đang đăng nhập vào AuditUserContext
/// để DbContext ghi Audit Log tự động biết ai đang thao tác.
/// </summary>
public class AuditUserMiddleware
{
    private readonly RequestDelegate _next;

    public AuditUserMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var idClaim = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var nameClaim = context.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;

                if (int.TryParse(idClaim, out var userId))
                    AuditUserContext.Set(userId, nameClaim);
            }

            await _next(context);
        }
        finally
        {
            AuditUserContext.Clear();
        }
    }
}
