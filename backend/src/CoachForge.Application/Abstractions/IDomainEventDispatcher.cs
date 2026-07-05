using CoachForge.Domain.Common;

namespace CoachForge.Application.Abstractions;

/// <summary>
/// Dispatches domain events from aggregate roots to the audit log and
/// the transactional outbox (Constitution Principle III, T025).
/// </summary>
public interface IDomainEventDispatcher
{
    /// <summary>
    /// Dispatch all pending domain events on the aggregate.
    /// Writes one row to <c>audit_events</c> and one to
    /// <c>outbox_messages</c> per event, in the caller's transaction.
    /// </summary>
    Task DispatchAsync(IAggregateRoot aggregate, CancellationToken cancellationToken = default);
}
