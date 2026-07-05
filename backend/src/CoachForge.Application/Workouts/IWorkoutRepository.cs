using CoachForge.Domain.Workouts;

namespace CoachForge.Application.Workouts;

/// <summary>Persistence port for <see cref="Workout"/>.</summary>
public interface IWorkoutRepository
{
    Task AddAsync(Workout workout, CancellationToken cancellationToken = default);
    Task<decimal> AdherenceRateAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default);
    Task<int> CountCompletedOrPartialAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default);
    Task<int> CountScheduledAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken = default);
}
