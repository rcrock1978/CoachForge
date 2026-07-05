using CoachForge.Domain.Workouts;
using MediatR;

namespace CoachForge.Application.Workouts.Queries;

public sealed record GetAthleteProgressQuery(Guid AthleteId, int PeriodDays = 30) : IRequest<AthleteProgress>;

public sealed class GetAthleteProgressQueryHandler : IRequestHandler<GetAthleteProgressQuery, AthleteProgress>
{
    private readonly IWorkoutRepository _workouts;

    public GetAthleteProgressQueryHandler(IWorkoutRepository workouts) => _workouts = workouts;

    public async Task<AthleteProgress> Handle(GetAthleteProgressQuery request, CancellationToken cancellationToken)
    {
        var adherence = await _workouts.AdherenceRateAsync(request.AthleteId, request.PeriodDays, cancellationToken).ConfigureAwait(false);
        var completed = await _workouts.CountCompletedOrPartialAsync(request.AthleteId, request.PeriodDays, cancellationToken).ConfigureAwait(false);
        var scheduled = await _workouts.CountScheduledAsync(request.AthleteId, request.PeriodDays, cancellationToken).ConfigureAwait(false);

        var trend = await ClassifyTrendAsync(request.AthleteId, request.PeriodDays, cancellationToken).ConfigureAwait(false);
        var adjustments = AdjustmentSuggestionPolicy.Suggest(adherence, completed, scheduled);

        return new AthleteProgress
        {
            AthleteId = request.AthleteId,
            TenantId = Guid.Empty, // set by the EF Core layer
            PeriodDays = request.PeriodDays,
            AdherenceRate = adherence,
            Trend = trend,
            SuggestedAdjustments = adjustments,
        };
    }

    private async Task<string> ClassifyTrendAsync(Guid athleteId, int periodDays, CancellationToken cancellationToken)
    {
        // Compare second-half vs first-half adherence; without prior data, "stable".
        var half = periodDays / 2;
        var recent = await _workouts.AdherenceRateAsync(athleteId, half, cancellationToken).ConfigureAwait(false);
        var prior = await _workouts.AdherenceRateAsync(athleteId, periodDays, cancellationToken).ConfigureAwait(false);
        if (recent - prior > 0.05m) return "improving";
        if (prior - recent > 0.05m) return "declining";
        return "stable";
    }
}

public static class AdjustmentSuggestionPolicy
{
    /// <summary>FR-005 triggers: progressive overload, missed week, partial week.</summary>
    public static IReadOnlyList<string> Suggest(decimal adherence, int completed, int scheduled)
    {
        var suggestions = new List<string>();
        if (scheduled == 0) return suggestions;

        if (adherence >= 0.9m)
        {
            suggestions.Add("Consider progressive overload (increase load 2.5–5%).");
        }
        if (adherence < 0.5m)
        {
            suggestions.Add("Adherence below 50% — consider a deload week.");
        }
        else if (adherence < 0.75m)
        {
            suggestions.Add("Partial week observed — extend the current phase by one week.");
        }
        return suggestions;
    }
}
