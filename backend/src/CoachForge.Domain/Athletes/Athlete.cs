using CoachForge.Domain.Common;

namespace CoachForge.Domain.Athletes;

/// <summary>
/// An athlete under coaching. Aggregate root; FR-001 / FR-013. The
/// <c>id</c> is server-generated UUIDv7 and unique within the
/// coach's <see cref="CoachAccount"/>; email is unique within the
/// same tenant. PII columns (email, date_of_birth, health_context)
/// are encrypted via <c>IColumnEncryptor</c> at the EF Core layer
/// (Constitution §Compliance).
/// </summary>
public sealed class Athlete : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<Athlete> Id { get; private set; }
    public Guid TenantId { get; set; }
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public DateOnly? DateOfBirth { get; private set; }
    public string? Sex { get; private set; }
    public decimal? HeightCm { get; private set; }
    public decimal? WeightKg { get; private set; }
    public TrainingExperience TrainingExperience { get; private set; }
    public IReadOnlyList<string> AvailableEquipment => _availableEquipment;
    public IReadOnlyList<Goal> Goals => _goals;
    public HealthContext HealthContext { get; private set; } = HealthContext.Empty;
    public string Timezone { get; private set; } = "UTC";
    public string CheckInCadence { get; private set; } = "weekly";
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private readonly List<string> _availableEquipment = new();
    private readonly List<Goal> _goals = new();

    private Athlete() { }

    public static Athlete Register(
        Guid tenantId,
        string email,
        string displayName,
        TrainingExperience experience,
        IReadOnlyList<Goal> goals,
        IReadOnlyList<string> availableEquipment,
        HealthContext healthContext,
        DateOnly? dateOfBirth,
        decimal? heightCm,
        decimal? weightKg,
        string? sex,
        string timezone,
        DateTimeOffset now)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant is required.", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Display name is required.", nameof(displayName));
        if (string.IsNullOrWhiteSpace(timezone)) throw new ArgumentException("Timezone is required.", nameof(timezone));

        var athlete = new Athlete
        {
            Id = UuidV7<Athlete>.New(),
            TenantId = tenantId,
            Email = email.Trim().ToLowerInvariant(),
            DisplayName = displayName,
            TrainingExperience = experience,
            HealthContext = healthContext ?? HealthContext.Empty,
            DateOfBirth = dateOfBirth,
            HeightCm = heightCm,
            WeightKg = weightKg,
            Sex = sex,
            Timezone = timezone,
            CheckInCadence = "weekly",
            CreatedAt = now,
            UpdatedAt = now,
        };
        athlete._goals.AddRange(goals);
        athlete._availableEquipment.AddRange(availableEquipment);
        athlete._domainEvents.Add(new AthleteRegisteredEvent(athlete.Id.Value, tenantId, athlete.Email, now));
        return athlete;
    }

    /// <summary>Update mutable profile fields (FR-001 acceptance #2).</summary>
    public void UpdateProfile(
        IReadOnlyList<Goal> goals,
        IReadOnlyList<string> availableEquipment,
        HealthContext healthContext,
        DateTimeOffset now)
    {
        _goals.Clear();
        _goals.AddRange(goals);
        _availableEquipment.Clear();
        _availableEquipment.AddRange(availableEquipment);
        HealthContext = healthContext ?? HealthContext.Empty;
        UpdatedAt = now;
        _domainEvents.Add(new AthleteProfileUpdatedEvent(Id.Value, TenantId, now));
    }

    /// <summary>Soft-delete (data-model.md; FR-011 longitudinal history).</summary>
    public void Archive(DateTimeOffset now)
    {
        if (DeletedAt is not null) return;
        DeletedAt = now;
        UpdatedAt = now;
        _domainEvents.Add(new AthleteArchivedEvent(Id.Value, TenantId, now));
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public enum TrainingExperience { Beginner, Intermediate, Advanced }

public sealed record AthleteRegisteredEvent(Guid AthleteId, Guid TenantId, string Email, DateTimeOffset OccurredAt) : IDomainEvent;
public sealed record AthleteProfileUpdatedEvent(Guid AthleteId, Guid TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
public sealed record AthleteArchivedEvent(Guid AthleteId, Guid TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
