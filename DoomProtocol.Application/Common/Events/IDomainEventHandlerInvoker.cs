using DoomProtocol.Domain.Common.Events;

namespace DoomProtocol.Application.Common.Events;

public interface IDomainEventHandlerInvoker
{
    Task InvokeAsync(IDomainEvent domainEvent);
}
