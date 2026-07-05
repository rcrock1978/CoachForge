using CoachForge.Application.Abstractions;
using CoachForge.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace CoachForge.Infrastructure.Audit;

/// <summary>
/// EF Core implementation of <see cref="IAuditWriter"/>. Inserts one
/// row into <c>audit_events</c> per call. The <c>audit_no_update</c>
/// DB trigger (T024) rejects any UPDATE/DELETE on this table.
/// </summary>
public sealed class AuditWriter : IAuditWriter
{
    private readonly CoachForgeDbContext _db;
    private readonly ILogger<AuditWriter> _logger;

    public AuditWriter(CoachForgeDbContext db, ILogger<AuditWriter> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task WriteAsync(
        Guid tenantId,
        Guid? actorUserId,
        string aggregateType,
        Guid aggregateId,
        string eventType,
        object payload,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken = default)
    {
        _db.AuditEvents.Add(new AuditEvent
        {
            Id = default, // bigserial
            TenantId = tenantId,
            ActorUserId = actorUserId,
            AggregateType = aggregateType,
            AggregateId = aggregateId,
            EventType = eventType,
            Payload = System.Text.Json.JsonSerializer.Serialize(payload),
            OccurredAt = occurredAt.UtcDateTime,
        });
        await Task.CompletedTask.ConfigureAwait(false);
        _logger.LogDebug("Audit {Type}/{Id} -> {EventType}", aggregateType, aggregateId, eventType);
    }
}
