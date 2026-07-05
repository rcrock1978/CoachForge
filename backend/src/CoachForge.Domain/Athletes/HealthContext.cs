using CoachForge.Domain.Common;

namespace CoachForge.Domain.Athletes;

/// <summary>
/// PII health context: injuries, conditions, free-text notes. The
/// entire value object is encrypted at the EF Core layer
/// (Constitution §Compliance; T028 <c>IColumnEncryptor</c>).
/// </summary>
public sealed class HealthContext : ValueObject
{
    public static readonly HealthContext Empty = new(Array.Empty<string>(), Array.Empty<string>(), string.Empty);

    public IReadOnlyList<string> Injuries { get; }
    public IReadOnlyList<string> Conditions { get; }
    public string Notes { get; }

    public HealthContext(IReadOnlyList<string> injuries, IReadOnlyList<string> conditions, string notes)
    {
        Injuries = injuries ?? Array.Empty<string>();
        Conditions = conditions ?? Array.Empty<string>();
        Notes = notes ?? string.Empty;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return string.Join('|', Injuries);
        yield return string.Join('|', Conditions);
        yield return Notes;
    }
}
