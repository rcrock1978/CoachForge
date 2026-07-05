using CoachForge.Application.Abstractions;
using CoachForge.Application.Programs;
using CoachForge.Domain.Programs;
using MediatR;

namespace CoachForge.Application.Programs.Commands;

public sealed record GenerateProgramCommand(
    Guid AthleteId,
    string GoalType,
    int DurationWeeks,
    int DaysPerWeek,
    int SessionDurationMin,
    IReadOnlyList<string>? FocusAreas) : IRequest<Program>;

public sealed class GenerateProgramCommandHandler : IRequestHandler<GenerateProgramCommand, Program>
{
    private readonly IProgramRepository _programs;
    private readonly IAthleteRepository _athletes;
    private readonly IAiProgramGenerator _generator;
    private readonly TimeProvider _clock;

    public GenerateProgramCommandHandler(
        IProgramRepository programs,
        IAthleteRepository athletes,
        IAiProgramGenerator generator,
        TimeProvider clock)
    {
        _programs = programs;
        _athletes = athletes;
        _generator = generator;
        _clock = clock;
    }

    public async Task<Program> Handle(GenerateProgramCommand request, CancellationToken cancellationToken)
    {
        var athlete = await _athletes.FindByIdAsync(request.AthleteId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Athlete {request.AthleteId} not found.");

        // Disallow a second InReview program for the same athlete.
        var existing = await _programs.FindInReviewByAthleteIdAsync(request.AthleteId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            throw new InvalidOperationException("An InReview program already exists for this athlete.");
        }

        var generated = await _generator.GenerateAsync(
            new AiProgramRequest(
                TenantId: athlete.TenantId,
                AthleteId: athlete.Id.Value,
                GoalType: request.GoalType,
                DurationWeeks: request.DurationWeeks,
                DaysPerWeek: request.DaysPerWeek,
                SessionDurationMin: request.SessionDurationMin,
                FocusAreas: request.FocusAreas ?? Array.Empty<string>()),
            cancellationToken).ConfigureAwait(false);

        var now = _clock.GetUtcNow();
        var program = Program.Generate(
            tenantId: athlete.TenantId,
            athleteId: athlete.Id.Value,
            title: generated.Title,
            goalType: generated.GoalType,
            durationWeeks: generated.DurationWeeks,
            startDate: generated.StartDate,
            phases: generated.Phases.Select(p => new Domain.Programs.ProgramPhase(
                p.Name, p.OrderIndex, p.WeekStart, p.WeekEnd, p.DeloadFlag)),
            now: now);

        await _programs.AddAsync(program, cancellationToken).ConfigureAwait(false);
        return program;
    }
}
