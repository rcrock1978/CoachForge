using CoachForge.Application.Wearables;
using CoachForge.Domain.Wearables;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

public sealed class WearableRepository : IWearableRepository
{
    private readonly CoachForgeDbContext _db;
    public WearableRepository(CoachForgeDbContext db) => _db = db;

    public Task<WearableConnection?> FindByAthleteAndProviderAsync(Guid athleteId, string provider, CancellationToken cancellationToken = default)
    {
        var p = provider.Trim().ToLower();
        return _db.Set<WearableConnection>().FirstOrDefaultAsync(c => c.AthleteId == athleteId && c.Provider == p, cancellationToken);
    }

    public async Task AddConnectionAsync(WearableConnection connection, CancellationToken cancellationToken = default)
    {
        await _db.Set<WearableConnection>().AddAsync(connection, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task AddMetricAsync(WearableMetric metric, CancellationToken cancellationToken = default)
    {
        await _db.Set<WearableMetric>().AddAsync(metric, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<WearableMetric?> LatestMetricAsync(Guid athleteId, string provider, string metricType, CancellationToken cancellationToken = default)
    {
        var p = provider.Trim().ToLower();
        var m = metricType.Trim().ToLower();
        return _db.Set<WearableMetric>()
            .Where(x => x.AthleteId == athleteId && x.Provider == p && x.MetricType == m)
            .OrderByDescending(x => x.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WearableMetric>> RecentMetricsAsync(Guid athleteId, int lookbackHours, CancellationToken cancellationToken = default)
    {
        var since = DateTimeOffset.UtcNow.AddHours(-lookbackHours);
        return await _db.Set<WearableMetric>()
            .Where(m => m.AthleteId == athleteId && m.RecordedAt >= since)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task UpdateConnectionCircuitAsync(Guid connectionId, CircuitState state, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var c = await _db.Set<WearableConnection>().FirstOrDefaultAsync(x => x.Id.Value == connectionId, cancellationToken).ConfigureAwait(false);
        if (c is null) return;
        c.SetCircuitState(state, now);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
