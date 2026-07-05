using CoachForge.Api.Middleware;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Api.Middleware;

/// <summary>
/// Per-request Npgsql connection helper: sets the
/// <c>app.tenant_id</c> session variable that PostgreSQL RLS
/// policies depend on (T013; research R-1).
/// </summary>
public sealed class TenantConnectionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantConnectionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context, CoachForgeDbContext db)
    {
        if (context.Items.TryGetValue(TenantResolutionMiddleware.TenantItemKey, out var raw) && raw is Guid tenant)
        {
            db.CurrentTenantId = tenant;
            if (context.Items.TryGetValue(TenantResolutionMiddleware.UserItemKey, out var actor) && actor is Guid userId)
            {
                db.CurrentActorUserId = userId;
            }

            var conn = db.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open)
            {
                await conn.OpenAsync(context.RequestAborted).ConfigureAwait(false);
            }
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT set_config('app.tenant_id', @t, true)";
            var p = cmd.CreateParameter();
            p.ParameterName = "@t";
            p.Value = tenant.ToString();
            cmd.Parameters.Add(p);
            await cmd.ExecuteNonQueryAsync(context.RequestAborted).ConfigureAwait(false);
        }

        await _next(context).ConfigureAwait(false);
    }
}
