using CoachForge.Application.Workouts;
using CoachForge.Application.Workouts.Commands;
using CoachForge.Application.Workouts.Queries;
using CoachForge.Domain.Workouts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1")]
public sealed class WorkoutsController : ControllerBase
{
    private readonly IMediator _mediator;
    public WorkoutsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("workouts")]
    public async Task<IActionResult> Log([FromBody] LogWorkoutRequest request, CancellationToken cancellationToken)
    {
        var workout = await _mediator.Send(new LogWorkoutCommand(
            request.AthleteId, request.ProgramId, request.Status,
            request.PerformedAt ?? DateTimeOffset.UtcNow,
            request.Rpe, request.Notes), cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/workouts/{workout.Id.Value}", new { id = workout.Id.Value, status = workout.Status.ToString() });
    }

    [HttpGet("athletes/{athleteId:guid}/progress")]
    public async Task<IActionResult> Progress(Guid athleteId, [FromQuery] string period = "30d", CancellationToken cancellationToken = default)
    {
        var periodDays = period switch { "90d" => 90, "all" => 3650, _ => 30 };
        var progress = await _mediator.Send(new GetAthleteProgressQuery(athleteId, periodDays), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            athleteId = progress.AthleteId,
            period = $"{periodDays}d",
            adherenceRate = progress.AdherenceRate,
            trend = progress.Trend,
            suggestedAdjustments = progress.SuggestedAdjustments,
        });
    }
}

public sealed record LogWorkoutRequest(
    Guid AthleteId,
    Guid? ProgramId,
    string Status,
    DateTimeOffset? PerformedAt,
    decimal? Rpe,
    string? Notes);
