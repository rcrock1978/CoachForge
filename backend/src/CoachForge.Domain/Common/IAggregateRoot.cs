namespace CoachForge.Domain.Common;

/// <summary>
/// Marker interface for aggregate roots (Constitution Principle II).
/// Every aggregate root publishes domain events through
/// <c>IDomainEventDispatcher</c> per T025 / T023 ArchUnitNET rule.
/// </summary>
public interface IAggregateRoot
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}

/// <summary>
/// Marker interface for entities scoped to a tenant (FR-010, RLS).
/// Lives in the Domain layer so aggregates can implement it without
/// taking a dependency on Infrastructure (Constitution Principle II:
/// Domain has zero framework dependencies).
/// </summary>
public interface ITenantScoped
{
    Guid TenantId { get; set; }
}
