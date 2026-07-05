using CoachForge.Application.Programs;
using CoachForge.Domain.Exercises;
using MediatR;

namespace CoachForge.Application.Exercises.Commands;

public sealed record CreateExerciseCommand(
    string Name,
    string Category,
    IReadOnlyList<string> PrimaryMuscles,
    IReadOnlyList<string> EquipmentRequired,
    IReadOnlyList<string> Contraindications,
    int Difficulty,
    string? MediaUrl) : IRequest<Exercise>;

public sealed class CreateExerciseCommandHandler : IRequestHandler<CreateExerciseCommand, Exercise>
{
    private readonly IExerciseRepository _exercises;
    private readonly TimeProvider _clock;

    public CreateExerciseCommandHandler(IExerciseRepository exercises, TimeProvider clock)
    {
        _exercises = exercises;
        _clock = clock;
    }

    public async Task<Exercise> Handle(CreateExerciseCommand request, CancellationToken cancellationToken)
    {
        var existing = await _exercises.FindByNameAsync(request.Name, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            throw new InvalidOperationException($"Exercise with name '{request.Name}' already exists in this tenant.");
        }

        var exercise = Exercise.Create(
            tenantId: Guid.Empty, // tenant is set by the EF Core / RLS layer
            name: request.Name,
            category: request.Category,
            primaryMuscles: request.PrimaryMuscles,
            equipmentRequired: request.EquipmentRequired,
            contraindications: request.Contraindications,
            difficulty: request.Difficulty,
            mediaUrl: request.MediaUrl,
            now: _clock.GetUtcNow());
        await _exercises.AddAsync(exercise, cancellationToken).ConfigureAwait(false);
        return exercise;
    }
}
