using CoachForge.Application.Exercises;
using CoachForge.Application.Exercises.Commands;
using CoachForge.Application.Exercises.Queries;
using CoachForge.Domain.Exercises;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class ExercisesController : ControllerBase
{
    private readonly IMediator _mediator;
    public ExercisesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("exercises")]
    public async Task<IActionResult> List([FromQuery] string? category, [FromQuery] string? equipment, [FromQuery] int? difficulty, CancellationToken cancellationToken)
    {
        var items = await _mediator.Send(new GetExerciseLibraryQuery(category, equipment, difficulty), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            items = items.Select(e => new { id = e.Id.Value, name = e.Name, category = e.Category, difficulty = e.Difficulty }),
            totalCount = items.Count,
        });
    }

    [HttpPost("exercises")]
    public async Task<IActionResult> Create([FromBody] CreateExerciseRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var exercise = await _mediator.Send(new CreateExerciseCommand(
                request.Name, request.Category, request.PrimaryMuscles,
                request.EquipmentRequired, request.Contraindications, request.Difficulty, request.MediaUrl), cancellationToken).ConfigureAwait(false);
            return Created($"/api/v1/exercises/{exercise.Id.Value}", new { id = exercise.Id.Value, name = exercise.Name });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails { Title = "Duplicate exercise", Detail = ex.Message, Status = 409 });
        }
    }

    [HttpPost("athletes/{athleteId:guid}/substitutions")]
    public async Task<IActionResult> Substitute(Guid athleteId, [FromBody] SubstitutionRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<SubstitutionReason>(request.Reason, ignoreCase: true, out var reason))
            return BadRequest(new ProblemDetails { Title = "Invalid reason", Detail = $"Unknown reason: {request.Reason}" });

        var suggestions = await _mediator.Send(new SuggestSubstitutionsQuery(athleteId, request.ExerciseId, reason, request.Context), cancellationToken).ConfigureAwait(false);
        return Ok(new { substitutions = suggestions });
    }
}

public sealed record CreateExerciseRequest(
    string Name,
    string Category,
    IReadOnlyList<string> PrimaryMuscles,
    IReadOnlyList<string> EquipmentRequired,
    IReadOnlyList<string> Contraindications,
    int Difficulty,
    string? MediaUrl);

public sealed record SubstitutionRequest(Guid ExerciseId, string Reason, string? Context);
