using NetArchTest.Rules;
using Xunit;

namespace CoachForge.Architecture.Tests;

/// <summary>
/// Layer-dependency rules (T023; Constitution Principle II).
/// Dependency direction MUST be Domain → Application → Infrastructure
/// → Presentation, and the Domain layer MUST have zero dependencies
/// on frameworks, EF Core, or ASP.NET Core. Implemented with
/// NetArchTest (ArchUnitNET equivalent) since the latter is not in
/// the local NuGet cache.
/// </summary>
public sealed class LayerDependencyTests
{
    private const string DomainNamespace = "CoachForge.Domain";
    private const string ApplicationNamespace = "CoachForge.Application";
    private const string InfrastructureNamespace = "CoachForge.Infrastructure";
    private const string ApiNamespace = "CoachForge.Api";

    [Fact]
    public void Domain_must_not_depend_on_Application_Infrastructure_or_Api()
    {
        var result = Types.InNamespace(DomainNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(ApplicationNamespace, InfrastructureNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain layer has forbidden dependencies:{Environment.NewLine}{string.Join(Environment.NewLine, result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Application_may_depend_on_Domain_only()
    {
        var result = Types.InNamespace(ApplicationNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application layer has forbidden dependencies:{Environment.NewLine}{string.Join(Environment.NewLine, result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Infrastructure_may_depend_on_Application_but_not_Api()
    {
        var result = Types.InNamespace(InfrastructureNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Infrastructure layer has forbidden dependencies on Api:{Environment.NewLine}{string.Join(Environment.NewLine, result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Domain_must_not_reference_EF_Core_or_AspNetCore()
    {
        var result = Types.InNamespace(DomainNamespace)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain layer references forbidden framework namespaces:{Environment.NewLine}{string.Join(Environment.NewLine, result.FailingTypeNames ?? Array.Empty<string>())}");
    }
}
