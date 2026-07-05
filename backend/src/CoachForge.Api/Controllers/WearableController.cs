using CoachForge.Application.Wearables;
using CoachForge.Application.Wearables.Commands;
using CoachForge.Application.Wearables.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoachForge.Api.Controllers;

[ApiController]
[Route("api/v1/athletes/{athleteId:guid}/wearable")]
public sealed class WearableController : ControllerBase
{
    private readonly IMediator _mediator;
    public WearableController(IMediator mediator) => _mediator = mediator;

    [HttpPost("connect")]
    public async Task<IActionResult> Connect(Guid athleteId, [FromBody] ConnectWearableRequest request, CancellationToken cancellationToken)
    {
        var connection = await _mediator.Send(new ConnectWearableCommand(athleteId, request.Provider), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            id = connection.Id.Value,
            provider = connection.Provider,
            status = connection.Status.ToString(),
            authUrl = $"/api/v1/athletes/{athleteId}/wearable/oauth?provider={request.Provider}",
        });
    }

    [HttpGet("metrics")]
    public async Task<IActionResult> Metrics(Guid athleteId, [FromQuery] string provider = "apple_health", CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(new GetWearableMetricsQuery(athleteId, provider), cancellationToken).ConfigureAwait(false);
        return Ok(new
        {
            connected = response.Connected,
            lastSync = response.LastSync,
            metrics = response.Metrics,
            degradation = response.Degradation,
        });
    }
}

public sealed record ConnectWearableRequest(string Provider);
