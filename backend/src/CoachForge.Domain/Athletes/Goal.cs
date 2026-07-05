using CoachForge.Domain.Common;

namespace CoachForge.Domain.Athletes;

/// <summary>
/// A training goal: type (e.g. "strength"), target, priority.
/// </summary>
public sealed class Goal : ValueObject
{
    public string Type { get; }
    public string Target { get; }
    public GoalPriority Priority { get; }

    public Goal(string type, string target, GoalPriority priority)
    {
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type is required.", nameof(type));
        if (string.IsNullOrWhiteSpace(target)) throw new ArgumentException("Target is required.", nameof(target));
        Type = type.Trim().ToLowerInvariant();
        Target = target.Trim();
        Priority = priority;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return Target;
        yield return Priority;
    }
}

public enum GoalPriority { Low, Medium, High }
