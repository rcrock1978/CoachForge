using System.Reflection;

namespace CoachForge.Infrastructure.Security;

/// <summary>
/// Marker attribute for properties whose value MUST be encrypted at
/// rest via <see cref="IColumnEncryptor"/> (Constitution §Compliance:
/// PII tagging). Applied to entity properties and enforced by an
/// ArchUnitNET rule (T029).
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class PiiTagAttribute : Attribute
{
    /// <summary>Reason for tagging (e.g. "email", "dob", "health_context").</summary>
    public string Reason { get; }

    public PiiTagAttribute(string reason) => Reason = reason;
}

/// <summary>Collects all properties decorated with <see cref="PiiTagAttribute"/>.</summary>
public static class PiiTagConvention
{
    public static IEnumerable<(Type Owner, PropertyInfo Property, string Reason)> Discover(Assembly assembly)
    {
        foreach (var type in assembly.GetTypes())
        {
            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var attr = prop.GetCustomAttribute<PiiTagAttribute>();
                if (attr is not null)
                {
                    yield return (type, prop, attr.Reason);
                }
            }
        }
    }
}
