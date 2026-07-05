using CoachForge.Application.Programs;
using CoachForge.Domain.Programs;
using MediatR;

namespace CoachForge.Application.Programs.Commands;

public sealed record TransitionProgramCommand(Guid ProgramId, ProgramState TargetState) : IRequest<Program>;

public sealed class TransitionProgramCommandHandler : IRequestHandler<TransitionProgramCommand, Program>
{
    private readonly IProgramRepository _programs;
    private readonly TimeProvider _clock;

    public TransitionProgramCommandHandler(IProgramRepository programs, TimeProvider clock)
    {
        _programs = programs;
        _clock = clock;
    }

    public async Task<Program> Handle(TransitionProgramCommand request, CancellationToken cancellationToken)
    {
        var program = await _programs.FindByIdAsync(request.ProgramId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Program {request.ProgramId} not found.");

        var now = _clock.GetUtcNow();
        switch (request.TargetState)
        {
            case ProgramState.Approved:
                program.Approve(Guid.Empty, now); // Actor wired in middleware in production.
                break;
            case ProgramState.Draft:
                program.Reject(Guid.Empty, now);
                break;
            case ProgramState.Active:
                program.Activate(now);
                break;
            case ProgramState.Completed:
                program.Complete(now);
                break;
            case ProgramState.Archived:
                program.Archive(now);
                break;
            default:
                throw new InvalidProgramStateException(program.State, program.State, $"transition to {request.TargetState}");
        }

        await _programs.AddAsync(program, cancellationToken).ConfigureAwait(false); // tracked update via DbContext
        return program;
    }
}
