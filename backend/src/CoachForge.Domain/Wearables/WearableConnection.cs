using CoachForge.Domain.Common;

namespace CoachForge.Domain.Wearables;

/// <summary>
/// Per-athlete wearable connection. Aggregate root; FR-009.
/// The OAuth tokens live in Azure Key Vault (T108); the
/// <c>external_user_id</c> is the only provider-side identifier
/// stored on this aggregate (PII; encrypted via IColumnEncryptor).
/// </summary>
public sealed class WearableConnection : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<WearableConnection> Id { get; private set; }
    public Guid TenantId { get; set; }
    public Guid AthleteId { get; private set; }
    public string Provider { get; private set; } = string.Empty;
    public string ExternalUserId { get; private set; } = string.Empty;
    public WearableStatus Status { get; private set; }
    public DateTimeOffset? LastSyncAt { get; private set; }
    public CircuitState Circuit { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private WearableConnection() { }

    public static WearableConnection Connect(
        Guid tenantId,
        Guid athleteId,
        string provider,
        string externalUserId,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(provider)) throw new ArgumentException("Provider is required.", nameof(provider));
        if (string.IsNullOrWhiteSpace(externalUserId)) throw new ArgumentException("External user id is required.", nameof(externalUserId));

        var c = new WearableConnection
        {
            Id = UuidV7<WearableConnection>.New(),
            TenantId = tenantId,
            AthleteId = athleteId,
            Provider = provider.Trim().ToLowerInvariant(),
            ExternalUserId = externalUserId,
            Status = WearableStatus.Connected,
            Circuit = CircuitState.Closed,
            CreatedAt = now,
            UpdatedAt = now,
        };
        c._domainEvents.Add(new WearableConnectedEvent(c.Id.Value, tenantId, athleteId, provider, now));
        return c;
    }

    public void RecordSync(DateTimeOffset now)
    {
        LastSyncAt = now;
        UpdatedAt = now;
    }

    public void SetCircuitState(CircuitState state, DateTimeOffset now)
    {
        Circuit = state;
        UpdatedAt = now;
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public enum WearableStatus { Connected, Disconnected, Error }
public enum CircuitState { Closed, Open, HalfOpen }

public sealed record WearableConnectedEvent(Guid ConnectionId, Guid TenantId, Guid AthleteId, string Provider, DateTimeOffset OccurredAt) : IDomainEvent;
