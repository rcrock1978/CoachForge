using CoachForge.Domain.Workouts;
using FluentAssertions;
using Xunit;

namespace CoachForge.Domain.Tests;

/// <summary>T065 — Workout aggregate status transitions.</summary>
public sealed class WorkoutStatusTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 2, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(WorkoutStatus.Completed)]
    [InlineData(WorkoutStatus.Partial)]
    [InlineData(WorkoutStatus.Missed)]
    public void Log_accepts_terminal_states(WorkoutStatus status)
    {
        var w = Workout.Log(Guid.NewGuid(), Guid.NewGuid(), null, status, Now, null, null, Now);
        w.Status.Should().Be(status);
        w.DomainEvents.OfType<WorkoutLoggedEvent>().Should().ContainSingle();
    }

    [Fact]
    public void Log_rejects_scheduled_state()
    {
        var act = () => Workout.Log(Guid.NewGuid(), Guid.NewGuid(), null, WorkoutStatus.Scheduled, Now, null, null, Now);
        act.Should().Throw<ArgumentException>();
    }
}
