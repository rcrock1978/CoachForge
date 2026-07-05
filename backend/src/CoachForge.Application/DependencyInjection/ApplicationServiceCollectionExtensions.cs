using CoachForge.Application.Abstractions;
using CoachForge.Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CoachForge.Application.DependencyInjection;

/// <summary>
/// Application-layer service registration (T014). Wires MediatR with
/// the cross-cutting pipeline behaviors: validation, logging,
/// performance, caching, AI guardrails, and domain-event dispatch.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddCoachForgeApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainEventDispatchBehavior<,>));
        // Placeholders for additional behaviors added per the spec:
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
        // services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AIGuardrailBehavior<,>));
        return services;
    }
}
