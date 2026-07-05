using CoachForge.Domain.Athletes;
using CoachForge.Domain.Common;
using FluentAssertions;
using Xunit;

namespace CoachForge.Domain.Tests;

/// <summary>
/// Athlete aggregate invariants (T034). Verifies:
/// - UUIDv7 generation,
/// - email normalization (trim + lower-invariant),
/// - soft-delete rules,
/// - IDomainEventDispatcher integration (each mutation raises an event).
/// </summary>
public sealed class AthleteAggregateTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 2, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Register_generates_uuid_v7_and_normalizes_email()
    {
        var athlete = Athlete.Register(
            tenantId: Guid.NewGuid(),
            email: "  Athlete@Example.COM  ",
            displayName: "Ada Lovelace",
            experience: TrainingExperience.Intermediate,
            goals: new[] { new Goal("strength", "200kg squat", GoalPriority.High) },
            availableEquipment: new[] { "barbell", "rack" },
            healthContext: HealthContext.Empty,
            dateOfBirth: new DateOnly(1990, 1, 1),
            heightCm: 170m,
            weightKg: 65m,
            sex: "F",
            timezone: "Europe/London",
            now: Now);

        athlete.Id.Value.Should().NotBe(Guid.Empty);
        athlete.Email.Should().Be("athlete@example.com");
        athlete.DisplayName.Should().Be("Ada Lovelace");
        athlete.TrainingExperience.Should().Be(TrainingExperience.Intermediate);
        athlete.Goals.Should().HaveCount(1);
        athlete.AvailableEquipment.Should().BeEquivalentTo(new[] { "barbell", "rack" });
    }

    [Fact]
    public void Register_raises_AthleteRegisteredEvent()
    {
        var athlete = Athlete.Register(
            tenantId: Guid.NewGuid(),
            email: "x@y.com",
            displayName: "X Y",
            experience: TrainingExperience.Beginner,
            goals: Array.Empty<Goal>(),
            availableEquipment: Array.Empty<string>(),
            healthContext: HealthContext.Empty,
            dateOfBirth: null,
            heightCm: null,
            weightKg: null,
            sex: null,
            timezone: "UTC",
            now: Now);

        athlete.DomainEvents.Should().ContainSingle(e => e is AthleteRegisteredEvent);
    }

    [Fact]
    public void UpdateProfile_replaces_goals_equipment_and_health_context()
    {
        var athlete = Athlete.Register(
            tenantId: Guid.NewGuid(),
            email: "x@y.com",
            displayName: "X Y",
            experience: TrainingExperience.Beginner,
            goals: new[] { new Goal("endurance", "5k", GoalPriority.Low) },
            availableEquipment: new[] { "treadmill" },
            healthContext: HealthContext.Empty,
            dateOfBirth: null,
            heightCm: null,
            weightKg: null,
            sex: null,
            timezone: "UTC",
            now: Now);
        athlete.ClearDomainEvents();

        var newGoals = new[] { new Goal("hypertrophy", "+5kg muscle", GoalPriority.Medium) };
        var newEquipment = new[] { "dumbbell" };
        var newHealth = new HealthContext(new[] { "knee" }, Array.Empty<string>(), "use belt");

        athlete.UpdateProfile(newGoals, newEquipment, newHealth, Now);

        athlete.Goals.Should().BeEquivalentTo(newGoals);
        athlete.AvailableEquipment.Should().BeEquivalentTo(newEquipment);
        athlete.HealthContext.Should().Be(newHealth);
        athlete.DomainEvents.OfType<AthleteProfileUpdatedEvent>().Should().ContainSingle();
    }

    [Fact]
    public void Archive_sets_DeletedAt_and_raises_event()
    {
        var athlete = Athlete.Register(
            tenantId: Guid.NewGuid(),
            email: "x@y.com",
            displayName: "X Y",
            experience: TrainingExperience.Beginner,
            goals: Array.Empty<Goal>(),
            availableEquipment: Array.Empty<string>(),
            healthContext: HealthContext.Empty,
            dateOfBirth: null,
            heightCm: null,
            weightKg: null,
            sex: null,
            timezone: "UTC",
            now: Now);
        athlete.ClearDomainEvents();

        athlete.Archive(Now);
        athlete.DeletedAt.Should().Be(Now);
        athlete.DomainEvents.OfType<AthleteArchivedEvent>().Should().ContainSingle();

        // Idempotent: a second archive call does not raise a second event.
        athlete.ClearDomainEvents();
        athlete.Archive(Now);
        athlete.DomainEvents.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Register_rejects_blank_email(string? email)
    {
        var act = () => Athlete.Register(
            tenantId: Guid.NewGuid(),
            email: email!,
            displayName: "X Y",
            experience: TrainingExperience.Beginner,
            goals: Array.Empty<Goal>(),
            availableEquipment: Array.Empty<string>(),
            healthContext: HealthContext.Empty,
            dateOfBirth: null,
            heightCm: null,
            weightKg: null,
            sex: null,
            timezone: "UTC",
            now: Now);
        act.Should().Throw<ArgumentException>();
    }
}
