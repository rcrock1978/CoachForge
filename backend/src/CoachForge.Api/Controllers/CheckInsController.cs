using CoachForge.Application.CheckIns;
using CoachForge.Application.CheckIns.Commands;
using CoachForge.Application.CheckIns.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1/athletes/{athleteId:guid}/checkins")]
public sealed class CheckInsController : ControllerBase
{
    private readonly IMediator _mediator;
    public CheckInsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Submit(Guid athleteId, [FromBody] SubmitCheckInRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var checkIn = await _mediator.Send(new SubmitCheckInCommand(
                athleteId, request.PeriodStart, request.PeriodEnd,
                request.MoodScore, request.SorenessScore, request.EnergyScore,
                request.FreeText, request.SelfReportedAdherence), cancellationToken).ConfigureAwait(false);
            return Created($"/api/v1/athletes/{athleteId}/checkins/{checkIn.Id.Value}",
                new { id = checkIn.Id.Value, summary = checkIn.Summary, summaryStatus = checkIn.Summary is null ? "pending" : "ready" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails { Title = "Invalid check-in", Detail = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> List(Guid athleteId, [FromQuery] int period = 90, CancellationToken cancellationToken = default)
    {
        var items = await _mediator.Send(new GetCheckInsQuery(athleteId, period), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            items = items.Select(c => new
            {
                id = c.Id.Value,
                periodStart = c.PeriodStart,
                periodEnd = c.PeriodEnd,
                moodScore = c.MoodScore,
                sorenessScore = c.SorenessScore,
                energyScore = c.EnergyScore,
                selfReportedAdherence = c.SelfReportedAdherence,
                summary = c.Summary,
                summaryStatus = c.Summary is null ? "pending" : "ready",
            }),
            totalCount = items.Count,
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid athleteId, Guid id, CancellationToken cancellationToken)
    {
        var c = await _mediator.Send(new GetCheckInQuery(id), cancellationToken).ConfigureAwait(false);
        return c is null ? NotFound() : Ok(new
        {
            id = c.Id.Value,
            periodStart = c.PeriodStart,
            periodEnd = c.PeriodEnd,
            summary = c.Summary,
            summaryStatus = c.Summary is null ? "pending" : "ready",
        });
    }
}

public sealed record SubmitCheckInRequest(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    int? MoodScore,
    int? SorenessScore,
    int? EnergyScore,
    string? FreeText,
    decimal SelfReportedAdherence);
