using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Application.Common.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents);
}
