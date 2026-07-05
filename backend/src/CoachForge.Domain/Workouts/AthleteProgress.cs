using CoachForge.Domain.Common;

namespace CoachForge.Domain.Workouts;

/// <summary>CQRS read model for the coach progress dashboard (FR-012).
/// Denormalized from <c>Workout</c> and <c>Program</c> to meet SC-004
/// latency budget (under 5s).</summary>
public sealed class AthleteProgress
{
    public Guid AthleteId { get; init; }
    public Guid TenantId { get; init; }
    public int PeriodDays { get; init; }
    public decimal AdherenceRate { get; init; } // 0..1
    public string Trend { get; init; } = "stable"; // improving | stable | declining
    public IReadOnlyList<string> SuggestedAdjustments { get; init; } = Array.Empty<string>();
}
