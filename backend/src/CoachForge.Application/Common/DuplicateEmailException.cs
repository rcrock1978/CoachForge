namespace CoachForge.Application.Common;

/// <summary>Raised when an athlete email already exists in the tenant (FR-013).</summary>
public sealed class DuplicateEmailException : Exception
{
    public string Email { get; }

    public DuplicateEmailException(string email)
        : base($"An athlete with email '{email}' already exists in this tenant.")
    {
        Email = email;
    }
}
