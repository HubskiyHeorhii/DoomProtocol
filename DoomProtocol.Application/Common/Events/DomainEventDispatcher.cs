using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Application.Common.Events;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IDomainEventHandlerInvoker _handlerInvoker;

    public DomainEventDispatcher(IDomainEventHandlerInvoker handlerInvoker)
    {
        _handlerInvoker = handlerInvoker;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents)
    {
        foreach (var domainEvent in domainEvents)
        {
            await _handlerInvoker.InvokeAsync(domainEvent);
        }
    }
}
