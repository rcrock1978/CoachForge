using CoachForge.Domain.Wearables;
using MediatR;

namespace CoachForge.Application.Wearables.Queries;

public sealed record GetWearableMetricsQuery(Guid AthleteId, string Provider) : IRequest<WearableMetricsResponse>;

public sealed class GetWearableMetricsQueryHandler : IRequestHandler<GetWearableMetricsQuery, WearableMetricsResponse>
{
    private readonly IWearableRepository _wearables;
    private readonly TimeProvider _clock;

    public GetWearableMetricsQueryHandler(IWearableRepository wearables, TimeProvider clock)
    {
        _wearables = wearables;
        _clock = clock;
    }

    public async Task<WearableMetricsResponse> Handle(GetWearableMetricsQuery request, CancellationToken cancellationToken)
    {
        var connection = await _wearables.FindByAthleteAndProviderAsync(request.AthleteId, request.Provider, cancellationToken).ConfigureAwait(false);
        if (connection is null)
        {
            return new WearableMetricsResponse(false, null, new Dictionary<string, decimal>(), null);
        }

        var lookback = connection.Circuit == CircuitState.Open ? 24 * 30 : 24; // last-known-good window
        var recent = await _wearables.RecentMetricsAsync(request.AthleteId, lookback, cancellationToken).ConfigureAwait(false);
        var metrics = recent
            .GroupBy(m => m.MetricType)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(m => m.RecordedAt).First().MetricValue);

        DegradationInfo? degradation = null;
        if (connection.Circuit != CircuitState.Closed)
        {
            var lastSync = connection.LastSyncAt ?? DateTimeOffset.MinValue;
            degradation = new DegradationInfo(
                Source: $"wearable.{request.Provider}",
                CircuitState: connection.Circuit.ToString().ToLowerInvariant(),
                LastSuccessAt: lastSync,
                StalenessSeconds: (int)(_clock.GetUtcNow() - lastSync).TotalSeconds,
                Message: "Using last-known data; provider is being retried in the background.");
        }

        return new WearableMetricsResponse(
            Connected: connection.Status == WearableStatus.Connected,
            LastSync: connection.LastSyncAt,
            Metrics: metrics,
            Degradation: degradation);
    }
}
