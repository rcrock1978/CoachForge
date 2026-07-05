namespace CoachForge.Application.Programs;

/// <summary>Port for the AI program-generation service (T051, FR-002, FR-015).</summary>
public interface IAiProgramGenerator
{
    /// <summary>
    /// Generate a periodized program. Returns the structured program
    /// payload that the handler will wrap in a <see cref="CoachForge.Domain.Programs.Program"/>
    /// aggregate. The implementation MUST emit a single
    /// <c>ai.call</c> activity (Constitution Principle V) and
    /// respect the Polly timeout (T020).
    /// </summary>
    Task<GeneratedProgram> GenerateAsync(
        AiProgramRequest request,
        CancellationToken cancellationToken = default);
}

public sealed record AiProgramRequest(
    Guid TenantId,
    Guid AthleteId,
    string GoalType,
    int DurationWeeks,
    int DaysPerWeek,
    int SessionDurationMin,
    IReadOnlyList<string> FocusAreas);

public sealed record GeneratedProgram(
    string Title,
    string GoalType,
    int DurationWeeks,
    DateOnly StartDate,
    IReadOnlyList<GeneratedPhase> Phases);

public sealed record GeneratedPhase(
    string Name,
    int OrderIndex,
    int WeekStart,
    int WeekEnd,
    bool DeloadFlag);
