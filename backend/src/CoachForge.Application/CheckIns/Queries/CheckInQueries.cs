using CoachForge.Domain.CheckIns;
using MediatR;

namespace CoachForge.Application.CheckIns.Queries;

public sealed record GetCheckInsQuery(Guid AthleteId, int PeriodDays = 90) : IRequest<IReadOnlyList<CheckIn>>;

public sealed class GetCheckInsQueryHandler : IRequestHandler<GetCheckInsQuery, IReadOnlyList<CheckIn>>
{
    private readonly ICheckInRepository _checkIns;
    public GetCheckInsQueryHandler(ICheckInRepository checkIns) => _checkIns = checkIns;

    public Task<IReadOnlyList<CheckIn>> Handle(GetCheckInsQuery request, CancellationToken cancellationToken)
        => _checkIns.ListAsync(request.AthleteId, request.PeriodDays, cancellationToken);
}

public sealed record GetCheckInQuery(Guid CheckInId) : IRequest<CheckIn?>;

public sealed class GetCheckInQueryHandler : IRequestHandler<GetCheckInQuery, CheckIn?>
{
    private readonly ICheckInRepository _checkIns;
    public GetCheckInQueryHandler(ICheckInRepository checkIns) => _checkIns = checkIns;

    public Task<CheckIn?> Handle(GetCheckInQuery request, CancellationToken cancellationToken)
        => _checkIns.FindByIdAsync(request.CheckInId, cancellationToken);
}
