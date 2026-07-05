using CoachForge.Domain.Athletes;

namespace CoachForge.Application.Athletes.Commands;

public sealed record CreateAthleteCommand(
    string Email,
    string DisplayName,
    string TrainingExperience,
    IReadOnlyList<CreateAthleteGoal> Goals,
    IReadOnlyList<string> AvailableEquipment,
    CreateAthleteHealthContext HealthContext,
    DateOnly? DateOfBirth,
    decimal? HeightCm,
    decimal? WeightKg,
    string? Sex,
    string Timezone) : MediatR.IRequest<Athlete>;

public sealed record CreateAthleteGoal(string Type, string Target, string Priority);

public sealed record CreateAthleteHealthContext(
    IReadOnlyList<string>? Injuries,
    IReadOnlyList<string>? Conditions,
    string? Notes);
