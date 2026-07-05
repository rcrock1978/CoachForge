using CoachForge.Application.Programs;
using CoachForge.Application.Programs.Commands;
using CoachForge.Application.Programs.Queries;
using CoachForge.Domain.Programs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1/athletes/{athleteId:guid}/programs")]
public sealed class ProgramsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProgramsController(IMediator mediator) => _mediator = mediator;

    /// <summary>Synchronous-when-fast (SC-002), async-when-slow program generation.</summary>
    [HttpPost("generate")]
    public async Task<IActionResult> Generate(
        Guid athleteId,
        [FromBody] GenerateProgramRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var program = await _mediator.Send(
                new GenerateProgramCommand(
                    athleteId,
                    request.GoalType,
                    request.DurationWeeks,
                    request.DaysPerWeek,
                    request.SessionDurationMin,
                    request.FocusAreas),
                cancellationToken).ConfigureAwait(false);
            return Created($"/api/v1/programs/{program.Id.Value}", ProgramResponse.From(program));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Title = "Generation conflict", Detail = ex.Message, Status = 409 });
        }
    }

    [HttpGet("/api/v1/programs/{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var program = await _mediator.Send(new GetProgramQuery(id), cancellationToken).ConfigureAwait(false);
        return program is null ? NotFound() : Ok(ProgramResponse.From(program));
    }

    [HttpPost("/api/v1/programs/{id:guid}/transitions")]
    public async Task<IActionResult> Transition(Guid id, [FromBody] TransitionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var program = await _mediator.Send(new TransitionProgramCommand(id, request.TargetState), cancellationToken).ConfigureAwait(false);
            return Ok(ProgramResponse.From(program));
        }
        catch (InvalidProgramStateException ex)
        {
            return UnprocessableEntity(new ProblemDetails { Title = "Illegal transition", Detail = ex.Message, Status = 422 });
        }
    }
}

[ApiController]
[Route("api/v1/programs")]
public sealed class ProgramsRootController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProgramsRootController(IMediator mediator) => _mediator = mediator;

    [HttpPost("{id:guid}/transitions")]
    public Task<IActionResult> Transition(Guid id, [FromBody] TransitionRequest request, CancellationToken cancellationToken)
        => new ProgramsController(_mediator).Transition(id, request, cancellationToken);
}

public sealed record GenerateProgramRequest(
    string GoalType,
    int DurationWeeks,
    int DaysPerWeek,
    int SessionDurationMin,
    IReadOnlyList<string>? FocusAreas);

public sealed record TransitionRequest(CoachForge.Domain.Programs.ProgramState TargetState);

public sealed record ProgramResponse(
    Guid Id,
    Guid AthleteId,
    string Title,
    string GoalType,
    int DurationWeeks,
    string State,
    DateOnly StartDate,
    DateOnly EndDate,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? ArchivedAt,
    DateTimeOffset CreatedAt)
{
    public static ProgramResponse From(CoachForge.Domain.Programs.Program p) => new(
        p.Id.Value,
        p.AthleteId,
        p.Title,
        p.GoalType,
        p.DurationWeeks,
        p.State.ToString(),
        p.StartDate,
        p.EndDate,
        p.ApprovedAt,
        p.CompletedAt,
        p.ArchivedAt,
        p.CreatedAt);
}
