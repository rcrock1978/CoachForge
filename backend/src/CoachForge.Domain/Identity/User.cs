namespace CoachForge.Domain.Identity;

using CoachForge.Domain.Common;

/// <summary>
/// An authenticated identity bound to an Entra ID OIDC subject claim
/// (research R-6, spec.md Key Entities). One <see cref="User"/> owns
/// one <see cref="CoachAccount"/>; athletes are also <see cref="User"/>
/// rows scoped to a coach's tenant for data isolation (FR-010).
/// </summary>
public sealed class User : IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public UuidV7<User> Id { get; private set; }
    public string EntraOid { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private User() { }

    public static User Register(string entraOid, string email, string displayName, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(entraOid)) throw new ArgumentException("Entra OID is required.", nameof(entraOid));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Display name is required.", nameof(displayName));

        var user = new User
        {
            Id = UuidV7<User>.New(),
            EntraOid = entraOid,
            Email = email.Trim().ToLowerInvariant(),
            DisplayName = displayName,
            CreatedAt = now,
            UpdatedAt = now,
        };
        user._domainEvents.Add(new UserRegisteredEvent(user.Id.Value, user.Email, now));
        return user;
    }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;
    public void ClearDomainEvents() => _domainEvents.Clear();
}

/// <summary>Raised when a new <see cref="User"/> is registered.</summary>
public sealed record UserRegisteredEvent(Guid UserId, string Email, DateTimeOffset OccurredAt) : IDomainEvent;
