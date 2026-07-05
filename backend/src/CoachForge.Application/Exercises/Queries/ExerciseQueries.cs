using CoachForge.Domain.Exercises;
using MediatR;

namespace CoachForge.Application.Exercises.Queries;

public sealed record GetExerciseLibraryQuery(string? Category, string? Equipment, int? Difficulty) : IRequest<IReadOnlyList<Exercise>>;

public sealed class GetExerciseLibraryQueryHandler : IRequestHandler<GetExerciseLibraryQuery, IReadOnlyList<Exercise>>
{
    private readonly IExerciseRepository _exercises;
    public GetExerciseLibraryQueryHandler(IExerciseRepository exercises) => _exercises = exercises;

    public Task<IReadOnlyList<Exercise>> Handle(GetExerciseLibraryQuery request, CancellationToken cancellationToken)
        => _exercises.ListAsync(request.Category, request.Equipment, request.Difficulty, cancellationToken);
}

public sealed record SuggestSubstitutionsQuery(Guid AthleteId, Guid ExerciseId, SubstitutionReason Reason, string? Context) : IRequest<IReadOnlyList<SubstitutionSuggestion>>;

public sealed class SuggestSubstitutionsQueryHandler : IRequestHandler<SuggestSubstitutionsQuery, IReadOnlyList<SubstitutionSuggestion>>
{
    private readonly IExerciseRepository _exercises;
    public SuggestSubstitutionsQueryHandler(IExerciseRepository exercises) => _exercises = exercises;

    public async Task<IReadOnlyList<SubstitutionSuggestion>> Handle(SuggestSubstitutionsQuery request, CancellationToken cancellationToken)
    {
        var target = await _exercises.FindByIdAsync(request.ExerciseId, cancellationToken).ConfigureAwait(false);
        if (target is null) return Array.Empty<SubstitutionSuggestion>();

        var all = await _exercises.ListAsync(null, null, null, cancellationToken).ConfigureAwait(false);
        var suggestions = all
            .Where(e => e.Id.Value != target.Id.Value)
            .Where(e => !e.Contraindications.Any(c => c.Equals(request.Reason.ToString(), StringComparison.OrdinalIgnoreCase)))
            .Select(e => new SubstitutionSuggestion
            {
                ExerciseId = e.Id.Value,
                Name = e.Name,
                RelevanceScore = Score(target, e),
                Reason = $"Same category ({e.Category}); {e.Difficulty}/5 difficulty",
            })
            .OrderByDescending(s => s.RelevanceScore)
            .Take(5)
            .ToList();
        return suggestions;
    }

    private static decimal Score(Domain.Exercises.Exercise target, Domain.Exercises.Exercise candidate) =>
        target.Category == candidate.Category ? 0.95m - (Math.Abs(target.Difficulty - candidate.Difficulty) * 0.05m) : 0.5m;
}
