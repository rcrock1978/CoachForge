using CoachForge.Application.Abstractions;
using CoachForge.Domain.Workouts;
using MediatR;

namespace CoachForge.Application.Workouts.Commands;

public sealed record LogWorkoutCommand(
    Guid AthleteId,
    Guid? ProgramId,
    string Status,
    DateTimeOffset PerformedAt,
    decimal? Rpe,
    string? Notes) : IRequest<Workout>;

public sealed class LogWorkoutCommandHandler : IRequestHandler<LogWorkoutCommand, Workout>
{
    private readonly IWorkoutRepository _workouts;
    private readonly IAthleteRepository _athletes;
    private readonly TimeProvider _clock;

    public LogWorkoutCommandHandler(IWorkoutRepository workouts, IAthleteRepository athletes, TimeProvider clock)
    {
        _workouts = workouts;
        _athletes = athletes;
        _clock = clock;
    }

    public async Task<Workout> Handle(LogWorkoutCommand request, CancellationToken cancellationToken)
    {
        var athlete = await _athletes.FindByIdAsync(request.AthleteId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Athlete {request.AthleteId} not found.");

        if (!Enum.TryParse<WorkoutStatus>(request.Status, ignoreCase: true, out var status))
            throw new ArgumentException($"Unknown workout status: {request.Status}", nameof(request.Status));

        var workout = Workout.Log(
            tenantId: athlete.TenantId,
            athleteId: athlete.Id.Value,
            programId: request.ProgramId,
            status: status,
            performedAt: request.PerformedAt,
            rpe: request.Rpe,
            notes: request.Notes,
            now: _clock.GetUtcNow());

        await _workouts.AddAsync(workout, cancellationToken).ConfigureAwait(false);
        return workout;
    }
}
