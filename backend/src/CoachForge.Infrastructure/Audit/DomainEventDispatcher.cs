using CoachForge.Application.Abstractions;
using CoachForge.Domain.Athletes;
using CoachForge.Domain.Common;
using CoachForge.Domain.Identity;
using CoachForge.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CoachForge.Infrastructure.Audit;

/// <summary>
/// EF Core implementation of <see cref="IDomainEventDispatcher"/>.
/// Writes one row to <c>audit_events</c> and one to
/// <c>outbox_messages</c> per event, in the caller's transaction
/// (Constitution Principle III, T025).
/// </summary>
public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly CoachForgeDbContext _db;
    private readonly IAuditWriter _audit;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(
        CoachForgeDbContext db,
        IAuditWriter audit,
        ILogger<DomainEventDispatcher> logger)
    {
        _db = db;
        _audit = audit;
        _logger = logger;
    }

    public async Task DispatchAsync(IAggregateRoot aggregate, CancellationToken cancellationToken = default)
    {
        var events = aggregate.DomainEvents;
        if (events.Count == 0)
        {
            return;
        }

        var aggregateType = aggregate.GetType().Name;
        var aggregateId = ExtractAggregateId(aggregate);

        foreach (var evt in events)
        {
            var payload = JsonSerializer.Serialize(evt);
            await _audit.WriteAsync(
                tenantId: _db.CurrentTenantId,
                actorUserId: _db.CurrentActorUserId,
                aggregateType: aggregateType,
                aggregateId: aggregateId,
                eventType: evt.GetType().Name,
                payload: evt,
                occurredAt: evt.OccurredAt,
                cancellationToken: cancellationToken).ConfigureAwait(false);

            _db.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.CreateVersion7(),
                TenantId = _db.CurrentTenantId,
                AggregateId = aggregateId,
                MessageType = evt.GetType().FullName ?? evt.GetType().Name,
                Payload = payload,
                CreatedAt = evt.OccurredAt.UtcDateTime,
            });
        }

        aggregate.ClearDomainEvents();
        _logger.LogDebug("Dispatched {Count} domain event(s) for {Type}/{Id}", events.Count, aggregateType, aggregateId);
    }

    private static Guid ExtractAggregateId(IAggregateRoot aggregate)
    {
        // Reflect on the aggregate's Id property; every IAggregateRoot
        // implementation exposes one. Avoids a hard dependency on a
        // specific Id shape.
        var idProp = aggregate.GetType().GetProperty("Id");
        if (idProp is null)
        {
            return Guid.Empty;
        }

        var value = idProp.GetValue(aggregate);
        return value switch
        {
            Guid g => g,
            UuidV7<User> u => u.Value,
            UuidV7<CoachAccount> c => c.Value,
            UuidV7<Athlete> a => a.Value,
            _ => Guid.TryParse(value?.ToString(), out var parsed) ? parsed : Guid.Empty,
        };
    }
}
