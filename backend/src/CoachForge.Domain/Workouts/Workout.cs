using CoachForge.Domain.Common;

namespace CoachForge.Domain.Workouts;

/// <summary>
/// A logged training session. Aggregate root; FR-004. Status
/// transitions: <c>scheduled → completed | partial | missed</c>
/// (data-model.md Validation Rules).
/// </summary>
public sealed class Workout : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<Workout> Id { get; private set; }
    public Guid TenantId { get; set; }
    public Guid AthleteId { get; private set; }
    public Guid? ProgramId { get; private set; }
    public WorkoutStatus Status { get; private set; }
    public DateTimeOffset? PerformedAt { get; private set; }
    public decimal? Rpe { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Workout() { }

    public static Workout Log(
        Guid tenantId,
        Guid athleteId,
        Guid? programId,
        WorkoutStatus status,
        DateTimeOffset performedAt,
        decimal? rpe,
        string? notes,
        DateTimeOffset now)
    {
        if (status == WorkoutStatus.Scheduled)
            throw new ArgumentException("Cannot log a workout in Scheduled state.", nameof(status));

        var workout = new Workout
        {
            Id = UuidV7<Workout>.New(),
            TenantId = tenantId,
            AthleteId = athleteId,
            ProgramId = programId,
            Status = status,
            PerformedAt = performedAt,
            Rpe = rpe,
            Notes = notes,
            CreatedAt = now,
            UpdatedAt = now,
        };
        workout._domainEvents.Add(new WorkoutLoggedEvent(workout.Id.Value, tenantId, athleteId, status, now));
        return workout;
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public enum WorkoutStatus { Scheduled, Completed, Partial, Missed }

public sealed record WorkoutLoggedEvent(Guid WorkoutId, Guid TenantId, Guid AthleteId, WorkoutStatus Status, DateTimeOffset OccurredAt) : IDomainEvent;
