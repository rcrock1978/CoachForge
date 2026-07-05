using CoachForge.Domain.Exercises;
using FluentAssertions;
using Xunit;

namespace CoachForge.Domain.Tests;

/// <summary>T078 — Exercise aggregate invariants.</summary>
public sealed class ExerciseAggregateTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 2, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_normalizes_name_and_category()
    {
        var e = Exercise.Create(
            tenantId: Guid.NewGuid(),
            name: "  Back Squat  ",
            category: "SQUAT",
            primaryMuscles: new[] { "quadriceps", "glutes" },
            equipmentRequired: new[] { "barbell", "rack" },
            contraindications: new[] { "knee injury" },
            difficulty: 4,
            mediaUrl: null,
            now: Now);
        e.Name.Should().Be("Back Squat");
        e.Category.Should().Be("squat");
        e.Difficulty.Should().Be(4);
        e.DomainEvents.OfType<ExerciseCreatedEvent>().Should().ContainSingle();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Create_rejects_out_of_range_difficulty(int d)
    {
        var act = () => Exercise.Create(
            Guid.NewGuid(), "Squat", "squat",
            Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>(),
            d, null, Now);
        act.Should().Throw<ArgumentException>();
    }
}
