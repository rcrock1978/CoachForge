using CoachForge.Application.Programs;
using CoachForge.Domain.Programs;
using MediatR;

namespace CoachForge.Application.Programs.Queries;

public sealed record GetProgramQuery(Guid ProgramId) : IRequest<Program?>;

public sealed class GetProgramQueryHandler : IRequestHandler<GetProgramQuery, Program?>
{
    private readonly IProgramRepository _programs;

    public GetProgramQueryHandler(IProgramRepository programs) => _programs = programs;

    public Task<Program?> Handle(GetProgramQuery request, CancellationToken cancellationToken)
        => _programs.FindByIdAsync(request.ProgramId, cancellationToken);
}
