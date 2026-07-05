using System.Text;
using CoachForge.Infrastructure.Idempotency;
using Microsoft.AspNetCore.Http;

namespace CoachForge.Api.Middleware;

/// <summary>
/// Honors <c>X-Idempotency-Key</c> on POST/PUT endpoints. Reserves
/// the key in <see cref="IIdempotencyStore"/>; replays the stored
/// response on duplicates (T026; contracts/api.md Idempotency).
/// </summary>
public sealed class IdempotencyMiddleware
{
    public const string HeaderName = "X-Idempotency-Key";
    public static readonly TimeSpan DefaultTtl = TimeSpan.FromHours(24);

    private readonly RequestDelegate _next;

    public IdempotencyMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context, IIdempotencyStore store)
    {
        if (!ShouldApply(context))
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var keyValues) || string.IsNullOrWhiteSpace(keyValues))
        {
            await _next(context).ConfigureAwait(false);
            return;
        }

        var key = keyValues.ToString();
        var tenant = context.Items["TenantId"]?.ToString() ?? "anonymous";

        var (proceed, existing) = await store.TryReserveAsync(tenant, key, DefaultTtl, context.RequestAborted).ConfigureAwait(false);
        if (!proceed)
        {
            if (existing is null)
            {
                // Same key in-flight; ask the client to retry later.
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsync("Idempotency key in flight; retry later.", context.RequestAborted).ConfigureAwait(false);
                return;
            }

            // Replay.
            context.Response.StatusCode = existing.StatusCode;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(existing.Body, context.RequestAborted).ConfigureAwait(false);
            return;
        }

        // Capture the response body so we can persist on success.
        var originalBody = context.Response.Body;
        await using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        try
        {
            await _next(context).ConfigureAwait(false);

            buffer.Position = 0;
            var bytes = buffer.ToArray();
            var bodyText = Encoding.UTF8.GetString(bytes);

            // Persist successful (2xx) responses for replay. 4xx/5xx
            // responses are released so the client can retry.
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                await store.StoreResponseAsync(tenant, key, context.Response.StatusCode, bodyText, DefaultTtl, context.RequestAborted).ConfigureAwait(false);
            }
            else
            {
                await store.ReleaseAsync(tenant, key, context.RequestAborted).ConfigureAwait(false);
            }

            buffer.Position = 0;
            await buffer.CopyToAsync(originalBody, context.RequestAborted).ConfigureAwait(false);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }

    private static bool ShouldApply(HttpContext context) =>
        HttpMethods.IsPost(context.Request.Method) || HttpMethods.IsPut(context.Request.Method);
}
