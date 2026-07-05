using System.ComponentModel.DataAnnotations.Schema;

namespace CoachForge.Infrastructure.Persistence;

/// <summary>
/// Transactional outbox row (Constitution Principle III; data-model.md
/// outbox_messages). Inserted in the same transaction as the aggregate
/// mutation; the outbox relay publishes to Service Bus when the
/// transaction commits.
/// </summary>
[Table("outbox_messages")]
public sealed class OutboxMessage
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("tenant_id")]
    public Guid TenantId { get; set; }

    [Column("aggregate_id")]
    public Guid AggregateId { get; set; }

    [Column("message_type")]
    public string MessageType { get; set; } = string.Empty;

    [Column("payload", TypeName = "jsonb")]
    public string Payload { get; set; } = "{}";

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("dispatched_at")]
    public DateTime? DispatchedAt { get; set; }

    [Column("attempt_count")]
    public int AttemptCount { get; set; }

    [Column("dead_lettered_at")]
    public DateTime? DeadLetteredAt { get; set; }
}
