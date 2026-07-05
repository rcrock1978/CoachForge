using CoachForge.Domain.Common;

namespace CoachForge.Domain.CheckIns;

/// <summary>
/// Periodic check-in. Aggregate root; FR-007. Unique per
/// (tenant_id, athlete_id, period_start) — re-submission replaces
/// the prior record (spec.md edge case).
/// </summary>
public sealed class CheckIn : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<CheckIn> Id { get; private set; }
    public Guid TenantId { get; set; }
    public Guid AthleteId { get; private set; }
    public DateOnly PeriodStart { get; private set; }
    public DateOnly PeriodEnd { get; private set; }
    public int? MoodScore { get; private set; }
    public int? SorenessScore { get; private set; }
    public int? EnergyScore { get; private set; }
    public string? FreeText { get; private set; }
    public decimal SelfReportedAdherence { get; private set; }
    public string? Summary { get; private set; }
    public DateTimeOffset? SummaryGeneratedAt { get; private set; }
    public string? SummaryCitations { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private CheckIn() { }

    public static CheckIn Submit(
        Guid tenantId,
        Guid athleteId,
        DateOnly periodStart,
        DateOnly periodEnd,
        int? moodScore,
        int? sorenessScore,
        int? energyScore,
        string? freeText,
        decimal selfReportedAdherence,
        DateTimeOffset now)
    {
        if (periodEnd < periodStart) throw new ArgumentException("periodEnd must be >= periodStart.", nameof(periodEnd));
        if (selfReportedAdherence < 0m || selfReportedAdherence > 1m)
            throw new ArgumentException("Adherence must be in [0,1].", nameof(selfReportedAdherence));
        ValidateScore(moodScore, nameof(moodScore));
        ValidateScore(sorenessScore, nameof(sorenessScore));
        ValidateScore(energyScore, nameof(energyScore));

        var checkIn = new CheckIn
        {
            Id = UuidV7<CheckIn>.New(),
            TenantId = tenantId,
            AthleteId = athleteId,
            PeriodStart = periodStart,
            PeriodEnd = periodEnd,
            MoodScore = moodScore,
            SorenessScore = sorenessScore,
            EnergyScore = energyScore,
            FreeText = freeText,
            SelfReportedAdherence = selfReportedAdherence,
            CreatedAt = now,
            UpdatedAt = now,
        };
        checkIn._domainEvents.Add(new CheckInSubmittedEvent(checkIn.Id.Value, tenantId, athleteId, now));
        return checkIn;
    }

    public void RecordSummary(string summary, string citations, DateTimeOffset now)
    {
        Summary = summary;
        SummaryGeneratedAt = now;
        SummaryCitations = citations;
        UpdatedAt = now;
    }

    private static void ValidateScore(int? score, string name)
    {
        if (score is int s && (s < 1 || s > 5))
            throw new ArgumentException($"{name} must be in [1,5].", name);
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public sealed record CheckInSubmittedEvent(Guid CheckInId, Guid TenantId, Guid AthleteId, DateTimeOffset OccurredAt) : IDomainEvent;
