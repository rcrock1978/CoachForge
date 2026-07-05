using CoachForge.Application.Abstractions;
using CoachForge.Domain.Athletes;
using MediatR;

namespace CoachForge.Application.Athletes.Queries;

public sealed record GetAthleteQuery(Guid AthleteId) : IRequest<Athlete?>;

public sealed class GetAthleteQueryHandler : IRequestHandler<GetAthleteQuery, Athlete?>
{
    private readonly IAthleteRepository _repo;

    public GetAthleteQueryHandler(IAthleteRepository repo) => _repo = repo;

    public Task<Athlete?> Handle(GetAthleteQuery request, CancellationToken cancellationToken)
        => _repo.FindByIdAsync(request.AthleteId, cancellationToken);
}
