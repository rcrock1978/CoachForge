using CoachForge.Application.Abstractions;
using CoachForge.Domain.Common;
using MediatR;

namespace CoachForge.Application.Behaviors;

/// <summary>
/// MediatR pipeline behavior that dispatches domain events on every
/// command that returns an <see cref="IAggregateRoot"/> (Constitution
/// Principle III; T014, T025, T023 ArchUnitNET rule).
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public sealed class DomainEventDispatchBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IDomainEventDispatcher _dispatcher;

    public DomainEventDispatchBehavior(IDomainEventDispatcher dispatcher) => _dispatcher = dispatcher;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next().ConfigureAwait(false);

        if (response is IAggregateRoot aggregate)
        {
            await _dispatcher.DispatchAsync(aggregate, cancellationToken).ConfigureAwait(false);
        }

        return response;
    }
}
