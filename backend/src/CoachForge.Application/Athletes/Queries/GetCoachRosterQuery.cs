using CoachForge.Application.Abstractions;
using CoachForge.Domain.Athletes;
using MediatR;

namespace CoachForge.Application.Athletes.Queries;

public sealed record GetCoachRosterQuery(int Page = 1, int PageSize = 20, string? Search = null) : IRequest<CoachRosterPage>;

public sealed record CoachRosterPage(IReadOnlyList<CoachRosterItem> Items, int TotalCount, int Page, int PageSize);

public sealed record CoachRosterItem(Guid AthleteId, string DisplayName, string Email, DateTimeOffset CreatedAt);

public sealed class GetCoachRosterQueryHandler : IRequestHandler<GetCoachRosterQuery, CoachRosterPage>
{
    private readonly IAthleteRepository _repo;

    public GetCoachRosterQueryHandler(IAthleteRepository repo) => _repo = repo;

    public async Task<CoachRosterPage> Handle(GetCoachRosterQuery request, CancellationToken cancellationToken)
    {
        var (athletes, total) = await _repo.ListAsync(request.Page, request.PageSize, request.Search, cancellationToken).ConfigureAwait(false);
        var items = athletes
            .Select(a => new CoachRosterItem(a.Id.Value, a.DisplayName, a.Email, a.CreatedAt))
            .ToList();
        return new CoachRosterPage(items, total, request.Page, request.PageSize);
    }
}
