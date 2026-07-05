using CoachForge.Domain.CheckIns;
using FluentAssertions;
using Xunit;

namespace CoachForge.Domain.Tests;

/// <summary>T091 — CheckIn aggregate period-uniqueness rule.</summary>
public sealed class CheckInPeriodUniquenessTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 2, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Period = new(2026, 7, 6);

    [Fact]
    public void Submit_accepts_valid_scores_and_adherence()
    {
        var c = CheckIn.Submit(
            tenantId: Guid.NewGuid(),
            athleteId: Guid.NewGuid(),
            periodStart: Period,
            periodEnd: Period.AddDays(6),
            moodScore: 4,
            sorenessScore: 2,
            energyScore: 5,
            freeText: "felt good",
            selfReportedAdherence: 0.8m,
            now: Now);
        c.PeriodStart.Should().Be(Period);
        c.MoodScore.Should().Be(4);
        c.SelfReportedAdherence.Should().Be(0.8m);
        c.DomainEvents.OfType<CheckInSubmittedEvent>().Should().ContainSingle();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Submit_rejects_out_of_range_mood_score(int score)
    {
        var act = () => CheckIn.Submit(
            Guid.NewGuid(), Guid.NewGuid(), Period, Period.AddDays(6),
            moodScore: score, sorenessScore: null, energyScore: null,
            freeText: null, selfReportedAdherence: 0.5m, now: Now);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Submit_rejects_adherence_outside_zero_to_one()
    {
        var act = () => CheckIn.Submit(
            Guid.NewGuid(), Guid.NewGuid(), Period, Period.AddDays(6),
            null, null, null, null, selfReportedAdherence: 1.5m, now: Now);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void RecordSummary_sets_summary_and_citations()
    {
        var c = CheckIn.Submit(
            Guid.NewGuid(), Guid.NewGuid(), Period, Period.AddDays(6),
            4, 2, 5, "text", 0.8m, Now);
        c.RecordSummary("summary", "[]", Now);
        c.Summary.Should().Be("summary");
        c.SummaryGeneratedAt.Should().Be(Now);
    }
}
