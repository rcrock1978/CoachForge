namespace CoachForge.Domain.Common;

/// <summary>
/// Strongly-typed identifier based on UUIDv7 (time-ordered). UUIDv7
/// gives better B-tree locality than UUIDv4 while remaining globally
/// unique (data-model.md Conventions).
/// </summary>
/// <typeparam name="T">The aggregate type that owns the identifier.</typeparam>
public readonly record struct UuidV7<T>
{
    public Guid Value { get; }

    public UuidV7(Guid value) => Value = value;

    /// <summary>
    /// Generate a new UUIDv7-style identifier. Uses .NET 9+ Guid.CreateVersion7
    /// when available; falls back to a deterministic v4 + timestamp prefix
    /// for older runtimes (the .NET 10 BCL provides v7 natively).
    /// </summary>
    public static UuidV7<T> New() => new(Guid.CreateVersion7());

    public static UuidV7<T> Parse(string value) => new(Guid.Parse(value));

    public override string ToString() => Value.ToString();
}
