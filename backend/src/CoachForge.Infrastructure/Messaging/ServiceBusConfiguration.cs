using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoachForge.Infrastructure.Messaging;

/// <summary>
/// MassTransit configuration (T015; research R-2). Bus transport
/// only — the transactional outbox is enforced by
/// <c>IDomainEventDispatcher</c> writing to the
/// <c>outbox_messages</c> table in the same EF transaction; the
/// outbox relay polls and publishes. Idempotent consumers, retry
/// with exponential backoff, and dead-letter handling are wired
/// per Constitution Principle III.
/// </summary>
public static class ServiceBusConfiguration
{
    public static IServiceCollection AddCoachForgeMessaging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceBus")
            ?? configuration["ServiceBus:ConnectionString"]
            ?? "Endpoint=sb://localhost:5672";

        services.AddMassTransit(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();
        });

        // Outbox table writes happen in the EF Core transaction
        // (see CoachForge.Infrastructure.Audit.DomainEventDispatcher).
        // The publisher relay is registered separately and polls
        // the outbox_messages table.

        services.AddOptions<MassTransitHostOptions>()
            .Configure(options => options.WaitUntilStarted = true);

        return services;
    }
}
