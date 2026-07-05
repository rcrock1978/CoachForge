using CoachForge.Application.Workouts;
using CoachForge.Domain.Workouts;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence.Repositories;

public sealed class WorkoutRepository : IWorkoutRepository
{
    private readonly CoachForgeDbContext _db;

    public WorkoutRepository(CoachForgeDbContext db) => _db = db;

    public async Task AddAsync(Workout workout, CancellationToken cancellationToken = default)
    {
        await _db.Set<Workout>().AddAsync(workout, cancellationToken).ConfigureAwait(false);
        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<decimal> AdherenceRateAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default)
    {
        var completed = await CountCompletedOrPartialAsync(athleteId, periodDays, cancellationToken).ConfigureAwait(false);
        var scheduled = await CountScheduledAsync(athleteId, periodDays, cancellationToken).ConfigureAwait(false);
        return scheduled == 0 ? 0m : (decimal)completed / scheduled;
    }

    public async Task<int> CountCompletedOrPartialAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default)
    {
        var since = DateTimeOffset.UtcNow.AddDays(-periodDays);
        return await _db.Set<Workout>()
            .Where(w => w.AthleteId == athleteId && w.PerformedAt >= since &&
                        (w.Status == WorkoutStatus.Completed || w.Status == WorkoutStatus.Partial))
            .CountAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<int> CountScheduledAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default)
        => await _db.Set<Workout>()
            .Where(w => w.AthleteId == athleteId && w.PerformedAt >= DateTimeOffset.UtcNow.AddDays(-periodDays))
            .CountAsync(cancellationToken).ConfigureAwait(false);
}
