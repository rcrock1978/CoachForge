using CoachForge.Application.Abstractions;
using CoachForge.Domain.CheckIns;
using MediatR;

namespace CoachForge.Application.CheckIns.Commands;

public sealed record SubmitCheckInCommand(
    Guid AthleteId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    int? MoodScore,
    int? SorenessScore,
    int? EnergyScore,
    string? FreeText,
    decimal SelfReportedAdherence) : IRequest<CheckIn>;

public sealed class SubmitCheckInCommandHandler : IRequestHandler<SubmitCheckInCommand, CheckIn>
{
    private readonly ICheckInRepository _checkIns;
    private readonly IAthleteRepository _athletes;
    private readonly TimeProvider _clock;

    public SubmitCheckInCommandHandler(ICheckInRepository checkIns, IAthleteRepository athletes, TimeProvider clock)
    {
        _checkIns = checkIns;
        _athletes = athletes;
        _clock = clock;
    }

    public async Task<CheckIn> Handle(SubmitCheckInCommand request, CancellationToken cancellationToken)
    {
        var athlete = await _athletes.FindByIdAsync(request.AthleteId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Athlete {request.AthleteId} not found.");

        var now = _clock.GetUtcNow();
        var checkIn = CheckIn.Submit(
            tenantId: athlete.TenantId,
            athleteId: athlete.Id.Value,
            periodStart: request.PeriodStart,
            periodEnd: request.PeriodEnd,
            moodScore: request.MoodScore,
            sorenessScore: request.SorenessScore,
            energyScore: request.EnergyScore,
            freeText: request.FreeText,
            selfReportedAdherence: request.SelfReportedAdherence,
            now: now);

        var existing = await _checkIns.FindByPeriodAsync(athlete.Id.Value, request.PeriodStart, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            // Per spec edge case: most recent check-in replaces the prior
            // for the same (athlete, period_start).
            await _checkIns.ReplaceForPeriodAsync(checkIn, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await _checkIns.AddAsync(checkIn, cancellationToken).ConfigureAwait(false);
        }
        return checkIn;
    }
}
