namespace CoachForge.Domain.Identity;

using CoachForge.Domain.Common;

/// <summary>
/// Tenant root. One row per coaching practice; one <see cref="User"/>
/// (the coach) owns it (spec.md FR-010; data-model.md coach_accounts).
/// Assistant-coach roles are out of scope for MVP.
/// </summary>
public sealed class CoachAccount : IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<CoachAccount> Id { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public UuidV7<User> OwnerUserId { get; private set; }
    public SubscriptionState SubscriptionState { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private CoachAccount() { }

    public static CoachAccount Open(UuidV7<User> ownerUserId, string displayName, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        var account = new CoachAccount
        {
            Id = UuidV7<CoachAccount>.New(),
            DisplayName = displayName,
            OwnerUserId = ownerUserId,
            SubscriptionState = SubscriptionState.Trial,
            CreatedAt = now,
            UpdatedAt = now,
        };
        account._domainEvents.Add(new CoachAccountOpenedEvent(account.Id.Value, ownerUserId.Value, now));
        return account;
    }

    public void Activate(DateTimeOffset now)
    {
        SubscriptionState = SubscriptionState.Active;
        UpdatedAt = now;
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

public enum SubscriptionState { Trial, Active, Suspended }

public sealed record CoachAccountOpenedEvent(Guid CoachAccountId, Guid OwnerUserId, DateTimeOffset OccurredAt) : IDomainEvent;
