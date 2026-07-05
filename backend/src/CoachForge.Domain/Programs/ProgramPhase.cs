using CoachForge.Domain.Common;

namespace CoachForge.Domain.Programs;

/// <summary>
/// A periodized phase of a program (e.g. "Hypertrophy Block 1").
/// </summary>
public sealed class ProgramPhase : ValueObject
{
    public string Name { get; }
    public int OrderIndex { get; }
    public bool DeloadFlag { get; }
    public int WeekStart { get; }
    public int WeekEnd { get; }

    public ProgramPhase(string name, int orderIndex, int weekStart, int weekEnd, bool deloadFlag = false)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        if (weekEnd < weekStart) throw new ArgumentException("weekEnd must be >= weekStart.", nameof(weekEnd));
        Name = name;
        OrderIndex = orderIndex;
        WeekStart = weekStart;
        WeekEnd = weekEnd;
        DeloadFlag = deloadFlag;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return OrderIndex;
        yield return WeekStart;
        yield return WeekEnd;
        yield return DeloadFlag;
    }
}
