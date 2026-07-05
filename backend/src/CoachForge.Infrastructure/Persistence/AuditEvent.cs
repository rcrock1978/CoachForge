using System.ComponentModel.DataAnnotations.Schema;

namespace CoachForge.Infrastructure.Persistence;

/// <summary>
/// Append-only log of state transitions and security-relevant
/// actions (FR-014; Constitution Principle IV). The
/// <c>audit_no_update</c> DB trigger (T024) rejects UPDATE/DELETE
/// on this table; ArchUnitNET (T023) enforces the same invariant in
/// the application layer.
/// </summary>
[Table("audit_events")]
public sealed class AuditEvent
{
    [Column("id")]
    public long Id { get; set; }

    [Column("tenant_id")]
    public Guid TenantId { get; set; }

    [Column("actor_user_id")]
    public Guid? ActorUserId { get; set; }

    [Column("aggregate_type")]
    public string AggregateType { get; set; } = string.Empty;

    [Column("aggregate_id")]
    public Guid AggregateId { get; set; }

    [Column("event_type")]
    public string EventType { get; set; } = string.Empty;

    [Column("payload", TypeName = "jsonb")]
    public string Payload { get; set; } = "{}";

    [Column("occurred_at")]
    public DateTime OccurredAt { get; set; }
}
