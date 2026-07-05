using System.Collections.Concurrent;

namespace CoachForge.Infrastructure.Idempotency;

/// <summary>
/// In-memory <see cref="IIdempotencyStore"/> for local dev and tests.
/// The production implementation (T026 follow-up) uses Redis with
/// <c>SETNX</c> + TTL semantics; this implementation provides the
/// same contract for unit tests and the local docker-compose stack.
/// </summary>
public sealed class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, (IdempotencyEntry? Entry, DateTimeOffset ExpiresAt)> _store = new();

    public Task<(bool Proceed, IdempotencyEntry? Existing)> TryReserveAsync(
        string tenantId, string key, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var composite = $"{tenantId}::{key}";
        var now = DateTimeOffset.UtcNow;

        if (_store.TryGetValue(composite, out var existing) && existing.ExpiresAt > now)
        {
            if (existing.Entry is null)
            {
                // Another in-flight request holds the reservation.
                return Task.FromResult((false, (IdempotencyEntry?)null));
            }
            return Task.FromResult((false, existing.Entry));
        }

        _store[composite] = (null, now + ttl);
        return Task.FromResult((true, (IdempotencyEntry?)null));
    }

    public Task StoreResponseAsync(
        string tenantId, string key, int statusCode, string body, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var composite = $"{tenantId}::{key}";
        _store[composite] = (new IdempotencyEntry(statusCode, body), DateTimeOffset.UtcNow + ttl);
        return Task.CompletedTask;
    }

    public Task ReleaseAsync(string tenantId, string key, CancellationToken cancellationToken = default)
    {
        _store.TryRemove($"{tenantId}::{key}", out _);
        return Task.CompletedTask;
    }
}
