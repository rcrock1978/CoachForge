namespace CoachForge.Domain.Common;

/// <summary>
/// Marker interface for domain events. Concrete events live in their
/// respective aggregate folders and are published via
/// <c>IDomainEventDispatcher</c> from the Application layer.
/// </summary>
public interface IDomainEvent
{
    /// <summary>UTC timestamp at which the event was raised.</summary>
    DateTimeOffset OccurredAt { get; }
}
