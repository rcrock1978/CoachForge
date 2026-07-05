using CoachForge.Domain.Common;

namespace CoachForge.Domain.Exercises;

/// <summary>CQRS read model for the substitution engine (T080).</summary>
public sealed class SubstitutionSuggestion
{
    public Guid ExerciseId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal RelevanceScore { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public enum SubstitutionReason { Injury, Equipment, Preference }
