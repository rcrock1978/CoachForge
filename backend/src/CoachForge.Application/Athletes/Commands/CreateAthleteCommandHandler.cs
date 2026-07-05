using CoachForge.Application.Abstractions;
using CoachForge.Application.Common;
using CoachForge.Domain.Athletes;
using FluentValidation;
using MediatR;

namespace CoachForge.Application.Athletes.Commands;

public sealed class CreateAthleteCommandHandler : IRequestHandler<CreateAthleteCommand, Athlete>
{
    private readonly IAthleteRepository _repo;
    private readonly IValidator<CreateAthleteCommand> _validator;
    private readonly TimeProvider _clock;

    public CreateAthleteCommandHandler(
        IAthleteRepository repo,
        IValidator<CreateAthleteCommand> validator,
        TimeProvider clock)
    {
        _repo = repo;
        _validator = validator;
        _clock = clock;
    }

    public async Task<Athlete> Handle(CreateAthleteCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken).ConfigureAwait(false);

        var experience = request.TrainingExperience.ToLowerInvariant() switch
        {
            "beginner" => TrainingExperience.Beginner,
            "intermediate" => TrainingExperience.Intermediate,
            "advanced" => TrainingExperience.Advanced,
            _ => throw new ValidationException($"Unknown experience level: {request.TrainingExperience}"),
        };

        var goals = request.Goals
            .Select(g => new Goal(g.Type, g.Target, ParsePriority(g.Priority)))
            .ToList();

        var health = new HealthContext(
            request.HealthContext?.Injuries ?? Array.Empty<string>(),
            request.HealthContext?.Conditions ?? Array.Empty<string>(),
            request.HealthContext?.Notes ?? string.Empty);

        var existing = await _repo.FindByEmailAsync(request.Email, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            throw new DuplicateEmailException(request.Email);
        }

        var now = _clock.GetUtcNow();
        var athlete = Athlete.Register(
            tenantId: Guid.Empty, // set by the EF Core / RLS layer; tenant middleware sets CurrentTenantId on the unit of work
            email: request.Email,
            displayName: request.DisplayName,
            experience: experience,
            goals: goals,
            availableEquipment: request.AvailableEquipment,
            healthContext: health,
            dateOfBirth: request.DateOfBirth,
            heightCm: request.HeightCm,
            weightKg: request.WeightKg,
            sex: request.Sex,
            timezone: request.Timezone,
            now: now);

        await _repo.AddAsync(athlete, cancellationToken).ConfigureAwait(false);
        return athlete;
    }

    private static GoalPriority ParsePriority(string priority) => priority?.ToLowerInvariant() switch
    {
        "low" => GoalPriority.Low,
        "high" => GoalPriority.High,
        _ => GoalPriority.Medium,
    };
}
