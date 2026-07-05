namespace CoachForge.Application.Abstractions;

/// <summary>
/// Persists domain events to the append-only <c>audit_events</c>
/// table (Constitution Principle IV; data-model.md audit_events).
/// </summary>
public interface IAuditWriter
{
    Task WriteAsync(
        Guid tenantId,
        Guid? actorUserId,
        string aggregateType,
        Guid aggregateId,
        string eventType,
        object payload,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken = default);
}
