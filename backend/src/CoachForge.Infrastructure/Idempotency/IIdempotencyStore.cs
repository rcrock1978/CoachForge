namespace CoachForge.Infrastructure.Idempotency;

/// <summary>
/// Persistent store for <c>X-Idempotency-Key</c> request fingerprints
/// (T026; contracts/api.md). Returns the original response payload
/// on replay so a retried POST returns the same 201/409 it returned
/// the first time. Backed by Redis in production; in-memory for dev.
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>
    /// Try to reserve a key. Returns <c>(true, null)</c> if the
    /// caller may proceed; <c>(false, response)</c> if the key
    /// already has a stored response (which the caller should
    /// replay verbatim).
    /// </summary>
    Task<(bool Proceed, IdempotencyEntry? Existing)> TryReserveAsync(
        string tenantId,
        string key,
        TimeSpan ttl,
        CancellationToken cancellationToken = default);

    /// <summary>Persist the response body for a reserved key.</summary>
    Task StoreResponseAsync(
        string tenantId,
        string key,
        int statusCode,
        string body,
        TimeSpan ttl,
        CancellationToken cancellationToken = default);

    /// <summary>Release a reservation without storing a response (e.g. on handler error).</summary>
    Task ReleaseAsync(string tenantId, string key, CancellationToken cancellationToken = default);
}

/// <summary>Stored idempotency response.</summary>
public sealed record IdempotencyEntry(int StatusCode, string Body);
