using CoachForge.Domain.Wearables;

namespace CoachForge.Application.Wearables;

/// <summary>Degradation block surfaced to clients when a provider
/// circuit breaker is open (FR-015; contracts/api.md).</summary>
public sealed record DegradationInfo(
    string Source,
    string CircuitState,
    DateTimeOffset LastSuccessAt,
    int StalenessSeconds,
    string Message);

public sealed record WearableMetricsResponse(
    bool Connected,
    DateTimeOffset? LastSync,
    IReadOnlyDictionary<string, decimal> Metrics,
    DegradationInfo? Degradation);

public interface IWearableRepository
{
    Task<WearableConnection?> FindByAthleteAndProviderAsync(Guid athleteId, string provider, CancellationToken cancellationToken = default);
    Task AddConnectionAsync(WearableConnection connection, CancellationToken cancellationToken = default);
    Task AddMetricAsync(WearableMetric metric, CancellationToken cancellationToken = default);
    Task<WearableMetric?> LatestMetricAsync(Guid athleteId, string provider, string metricType, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WearableMetric>> RecentMetricsAsync(Guid athleteId, int lookbackHours, CancellationToken cancellationToken = default);
    Task UpdateConnectionCircuitAsync(Guid connectionId, CircuitState state, DateTimeOffset now, CancellationToken cancellationToken = default);
}
