using CoachForge.Application.Wearables;
using CoachForge.Domain.Wearables;
using MediatR;

namespace CoachForge.Application.Wearables.Commands;

public sealed record ConnectWearableCommand(Guid AthleteId, string Provider) : IRequest<WearableConnection>;

public sealed class ConnectWearableCommandHandler : IRequestHandler<ConnectWearableCommand, WearableConnection>
{
    private readonly IWearableRepository _wearables;
    private readonly CoachForge.Application.Abstractions.IAthleteRepository _athletes;
    private readonly TimeProvider _clock;

    public ConnectWearableCommandHandler(IWearableRepository wearables, CoachForge.Application.Abstractions.IAthleteRepository athletes, TimeProvider clock)
    {
        _wearables = wearables;
        _athletes = athletes;
        _clock = clock;
    }

    public async Task<WearableConnection> Handle(ConnectWearableCommand request, CancellationToken cancellationToken)
    {
        var athlete = await _athletes.FindByIdAsync(request.AthleteId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Athlete {request.AthleteId} not found.");

        var existing = await _wearables.FindByAthleteAndProviderAsync(athlete.Id.Value, request.Provider, cancellationToken).ConfigureAwait(false);
        if (existing is not null) return existing;

        // OAuth 2.0 flows (T108):
        //   - Apple Health / Google Fit: Authorization Code + PKCE
        //   - Garmin / Fitbit: device authorization grant
        // Tokens are stored in Key Vault; external_user_id is captured
        // from the provider's userinfo response.
        var connection = WearableConnection.Connect(
            tenantId: athlete.TenantId,
            athleteId: athlete.Id.Value,
            provider: request.Provider,
            externalUserId: $"pending-{request.Provider}",
            now: _clock.GetUtcNow());
        await _wearables.AddConnectionAsync(connection, cancellationToken).ConfigureAwait(false);
        return connection;
    }
}
