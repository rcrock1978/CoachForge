using CoachForge.Application.Workouts.Queries;
using FluentAssertions;
using Xunit;

namespace CoachForge.Application.Tests;

/// <summary>T066 — Adjustment-suggestion policy unit tests (FR-005 triggers).</summary>
public sealed class AdjustmentSuggestionPolicyTests
{
    [Fact]
    public void No_suggestions_when_no_scheduled_workouts()
    {
        AdjustmentSuggestionPolicy.Suggest(0m, completed: 0, scheduled: 0).Should().BeEmpty();
    }

    [Fact]
    public void Suggests_progressive_overload_when_adherence_is_high()
    {
        var suggestions = AdjustmentSuggestionPolicy.Suggest(adherence: 0.95m, completed: 19, scheduled: 20);
        suggestions.Should().Contain(s => s.Contains("progressive overload", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Suggests_deload_when_adherence_below_50_percent()
    {
        var suggestions = AdjustmentSuggestionPolicy.Suggest(adherence: 0.3m, completed: 3, scheduled: 10);
        suggestions.Should().Contain(s => s.Contains("deload", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Suggests_extending_phase_when_adherence_50_to_75_percent()
    {
        var suggestions = AdjustmentSuggestionPolicy.Suggest(adherence: 0.6m, completed: 6, scheduled: 10);
        suggestions.Should().Contain(s => s.Contains("extend", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Adherence_75_to_90_emits_no_suggestion()
    {
        AdjustmentSuggestionPolicy.Suggest(adherence: 0.8m, completed: 8, scheduled: 10).Should().BeEmpty();
    }
}
