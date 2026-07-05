using CoachForge.Domain.Common;

namespace CoachForge.Domain.Wearables;

/// <summary>Time-series wearable metric (FR-009).</summary>
public sealed class WearableMetric : IAggregateRoot, ITenantScoped
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<WearableMetric> Id { get; private set; }
    public Guid TenantId { get; set; }
    public Guid AthleteId { get; private set; }
    public string Provider { get; private set; } = string.Empty;
    public string MetricType { get; private set; } = string.Empty;
    public decimal MetricValue { get; private set; }
    public DateTimeOffset RecordedAt { get; private set; }
    public DateTimeOffset IngestedAt { get; private set; }

    private WearableMetric() { }

    public static WearableMetric Ingest(
        Guid tenantId, Guid athleteId, string provider, string metricType, decimal value,
        DateTimeOffset recordedAt, DateTimeOffset ingestedAt)
    {
        if (string.IsNullOrWhiteSpace(provider)) throw new ArgumentException("Provider is required.", nameof(provider));
        if (string.IsNullOrWhiteSpace(metricType)) throw new ArgumentException("Metric type is required.", nameof(metricType));

        return new WearableMetric
        {
            Id = UuidV7<WearableMetric>.New(),
            TenantId = tenantId,
            AthleteId = athleteId,
            Provider = provider.Trim().ToLowerInvariant(),
            MetricType = metricType.Trim().ToLowerInvariant(),
            MetricValue = value,
            RecordedAt = recordedAt,
            IngestedAt = ingestedAt,
        };
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}
