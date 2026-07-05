using System.Security.Claims;

namespace CoachForge.Api.Middleware;

/// <summary>
/// Reads the validated OIDC bearer token, derives the
/// <c>CoachAccount</c> (tenant) and acting <c>User</c> from claims,
/// and sets them on the current <see cref="HttpContext"/> items
/// (T012; research R-6).
/// </summary>
public sealed class TenantResolutionMiddleware
{
    public const string TenantItemKey = "TenantId";
    public const string UserItemKey = "ActorUserId";

    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        var user = context.User;
        if (user.Identity?.IsAuthenticated == true)
        {
            var tenant = user.FindFirst("coach_account_id")?.Value
                ?? user.FindFirst(ClaimTypes.GroupSid)?.Value;
            var actor = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst("sub")?.Value;

            if (Guid.TryParse(tenant, out var t))
            {
                context.Items[TenantItemKey] = t;
            }
            if (Guid.TryParse(actor, out var u))
            {
                context.Items[UserItemKey] = u;
            }
        }
        await _next(context).ConfigureAwait(false);
    }
}
