using CoachForge.Domain.Common;

namespace CoachForge.Domain.Programs;

/// <summary>
/// Periodized training program. Aggregate root; FR-002 / FR-014.
/// Lifecycle: <c>Draft → InReview → Approved → Active → Completed →
/// Archived</c>. Transitions are enforced in the domain; the
/// database has no <c>CHECK</c> constraint on <c>state</c> so the
/// lifecycle can evolve without migrations (data-model.md).
/// </summary>
public sealed class Program : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<Program> Id { get; private set; }
    public Guid TenantId { get; set; }
    public Guid AthleteId { get; private set; }
    public ProgramState State { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string GoalType { get; private set; } = string.Empty;
    public int DurationWeeks { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset? ArchivedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private readonly List<ProgramPhase> _phases = new();
    public IReadOnlyList<ProgramPhase> Phases => _phases;

    private Program() { }

    public static Program Generate(
        Guid tenantId,
        Guid athleteId,
        string title,
        string goalType,
        int durationWeeks,
        DateOnly startDate,
        IEnumerable<ProgramPhase> phases,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (string.IsNullOrWhiteSpace(goalType)) throw new ArgumentException("Goal type is required.", nameof(goalType));
        if (durationWeeks <= 0) throw new ArgumentException("Duration must be > 0.", nameof(durationWeeks));

        var program = new Program
        {
            Id = UuidV7<Program>.New(),
            TenantId = tenantId,
            AthleteId = athleteId,
            State = ProgramState.InReview, // FR-002: generated straight to InReview
            Title = title,
            GoalType = goalType,
            DurationWeeks = durationWeeks,
            StartDate = startDate,
            EndDate = startDate.AddDays(durationWeeks * 7 - 1),
            CreatedAt = now,
            UpdatedAt = now,
        };
        program._phases.AddRange(phases);
        program._domainEvents.Add(new ProgramGeneratedEvent(program.Id.Value, tenantId, athleteId, now));
        return program;
    }

    /// <summary>Approve an InReview program (FR-014).</summary>
    public void Approve(Guid approverUserId, DateTimeOffset now)
    {
        if (State != ProgramState.InReview)
            throw new InvalidProgramStateException(ProgramState.InReview, State, nameof(Approve));
        State = ProgramState.Approved;
        ApprovedAt = now;
        ApprovedByUserId = approverUserId;
        UpdatedAt = now;
        _domainEvents.Add(new ProgramStateChangedEvent(Id.Value, TenantId, ProgramState.InReview, State, approverUserId, now));
    }

    /// <summary>Reject an InReview program and return it to Draft (FR-014).</summary>
    public void Reject(Guid approverUserId, DateTimeOffset now)
    {
        if (State != ProgramState.InReview)
            throw new InvalidProgramStateException(ProgramState.InReview, State, nameof(Reject));
        State = ProgramState.Draft;
        UpdatedAt = now;
        _domainEvents.Add(new ProgramStateChangedEvent(Id.Value, TenantId, ProgramState.InReview, State, approverUserId, now));
    }

    public void Activate(DateTimeOffset now)
    {
        if (State != ProgramState.Approved)
            throw new InvalidProgramStateException(ProgramState.Approved, State, nameof(Activate));
        State = ProgramState.Active;
        UpdatedAt = now;
        _domainEvents.Add(new ProgramStateChangedEvent(Id.Value, TenantId, ProgramState.Approved, State, null, now));
    }

    public void Complete(DateTimeOffset now)
    {
        if (State != ProgramState.Active)
            throw new InvalidProgramStateException(ProgramState.Active, State, nameof(Complete));
        State = ProgramState.Completed;
        CompletedAt = now;
        UpdatedAt = now;
        _domainEvents.Add(new ProgramStateChangedEvent(Id.Value, TenantId, ProgramState.Active, State, null, now));
    }

    public void Archive(DateTimeOffset now)
    {
        if (State != ProgramState.Completed)
            throw new InvalidProgramStateException(ProgramState.Completed, State, nameof(Archive));
        State = ProgramState.Archived;
        ArchivedAt = now;
        UpdatedAt = now;
        _domainEvents.Add(new ProgramStateChangedEvent(Id.Value, TenantId, ProgramState.Completed, State, null, now));
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public enum ProgramState { Draft, InReview, Approved, Active, Completed, Archived }

public sealed class InvalidProgramStateException : Exception
{
    public ProgramState Expected { get; }
    public ProgramState Actual { get; }
    public string Operation { get; }

    public InvalidProgramStateException(ProgramState expected, ProgramState actual, string operation)
        : base($"Cannot {operation} a program in state {actual}; expected {expected}.")
    {
        Expected = expected;
        Actual = actual;
        Operation = operation;
    }
}

public sealed record ProgramGeneratedEvent(Guid ProgramId, Guid TenantId, Guid AthleteId, DateTimeOffset OccurredAt) : IDomainEvent;
public sealed record ProgramStateChangedEvent(Guid ProgramId, Guid TenantId, ProgramState From, ProgramState To, Guid? ActorUserId, DateTimeOffset OccurredAt) : IDomainEvent;
