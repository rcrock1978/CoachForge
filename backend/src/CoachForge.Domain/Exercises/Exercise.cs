using CoachForge.Domain.Common;

namespace CoachForge.Domain.Exercises;

/// <summary>
/// Library entry. Aggregate root; FR-006. Each CoachAccount has
/// its own library (no cross-tenant sharing in MVP). Unique by
/// (tenant_id, name).
/// </summary>
public sealed class Exercise : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<Exercise> Id { get; private set; }
    public Guid TenantId { get; set; }
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public IReadOnlyList<string> PrimaryMuscles => _primaryMuscles;
    public IReadOnlyList<string> EquipmentRequired => _equipment;
    public IReadOnlyList<string> Contraindications => _contraindications;
    public int Difficulty { get; private set; }
    public string? MediaUrl { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private readonly List<string> _primaryMuscles = new();
    private readonly List<string> _equipment = new();
    private readonly List<string> _contraindications = new();

    private Exercise() { }

    public static Exercise Create(
        Guid tenantId,
        string name,
        string category,
        IReadOnlyList<string> primaryMuscles,
        IReadOnlyList<string> equipmentRequired,
        IReadOnlyList<string> contraindications,
        int difficulty,
        string? mediaUrl,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category is required.", nameof(category));
        if (difficulty < 1 || difficulty > 5) throw new ArgumentException("Difficulty must be 1..5.", nameof(difficulty));

        var exercise = new Exercise
        {
            Id = UuidV7<Exercise>.New(),
            TenantId = tenantId,
            Name = name.Trim(),
            Category = category.Trim().ToLowerInvariant(),
            Difficulty = difficulty,
            MediaUrl = mediaUrl,
            CreatedAt = now,
            UpdatedAt = now,
        };
        exercise._primaryMuscles.AddRange(primaryMuscles);
        exercise._equipment.AddRange(equipmentRequired);
        exercise._contraindications.AddRange(contraindications);
        exercise._domainEvents.Add(new ExerciseCreatedEvent(exercise.Id.Value, tenantId, now));
        return exercise;
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public sealed record ExerciseCreatedEvent(Guid ExerciseId, Guid TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
