using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Application.Common.Events;

public interface IDomainEventHandler<TEvent>
    where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent);
}
